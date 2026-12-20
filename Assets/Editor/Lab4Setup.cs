using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Меню Tools > Lab 4 Setup: анімації, головне меню, ігровий UI
public static class Lab4Setup
{
    private const string Sheet = "Assets/Sprites/skier.png";

    [MenuItem("Tools/Lab 4 Setup")]
    private static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var importer = (TextureImporter)AssetImporter.GetAtPath(Sheet);
        if (importer == null)
        {
            Debug.LogError("Покладіть skier.png у папку Assets/Sprites.");
            return;
        }
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(Sheet)
            .OfType<Sprite>().OrderBy(s => s.rect.x).ToArray();
        if (frames.Length != 4)
        {
            Debug.LogError("Спочатку розріжте skier.png на 4 спрайти 32x32 (Sprite Editor > Slice > Apply).");
            return;
        }
        if (TMP_Settings.instance == null)
        {
            Debug.LogError("Імпортуйте Window > TextMeshPro > Import TMP Essential Resources.");
            return;
        }

        BuildGame(BuildAnimator(frames), frames[0]);
        BuildMenu();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Menu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
        };
        Debug.Log("Лабу 4 налаштовано. Натисніть Play у сцені Menu.");
    }

    private static AnimatorController BuildAnimator(Sprite[] f)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        var controller = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Skier.controller");
        controller.AddParameter("IsSpinning", AnimatorControllerParameterType.Bool);

        var machine = controller.layers[0].stateMachine;
        var ride = machine.AddState("Ride");
        ride.motion = Clip("Ride", f[0], f[1]);
        var spin = machine.AddState("Spin");
        spin.motion = Clip("Spin", f[2], f[3]);
        machine.defaultState = ride;

        Link(ride, spin, AnimatorConditionMode.If);
        Link(spin, ride, AnimatorConditionMode.IfNot);
        return controller;
    }

    private static void Link(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0f;
        t.AddCondition(mode, 0f, "IsSpinning");
    }

    private static AnimationClip Clip(string name, Sprite a, Sprite b)
    {
        var clip = new AnimationClip { frameRate = 6 };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, new[]
        {
            new ObjectReferenceKeyframe { time = 0f, value = a },
            new ObjectReferenceKeyframe { time = 1f / 6f, value = b }
        });
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, "Assets/Animations/" + name + ".anim");
        return clip;
    }

    private static void BuildGame(AnimatorController animatorController, Sprite firstFrame)
    {
        // Копія траси з лаби 3, сама Lab3 не змінюється
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Lab3.unity");
        var player = Object.FindAnyObjectByType<PlayerController>();

        foreach (var part in new[] { "Body", "Head" })
        {
            var child = player.transform.Find(part);
            if (child != null) Object.DestroyImmediate(child.gameObject);
        }

        var skier = new GameObject("Skier");
        skier.transform.SetParent(player.transform, false);
        skier.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        var renderer = skier.AddComponent<SpriteRenderer>();
        renderer.sprite = firstFrame;
        renderer.sortingOrder = 1;
        var animator = skier.AddComponent<Animator>();
        animator.runtimeAnimatorController = animatorController;
        Set(player, "animator", animator);

        var canvas = BuildCanvas();
        var ui = canvas.gameObject.AddComponent<GameUI>();

        var counter = Label(canvas, "Flips: 0", 40);
        var rect = counter.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(30f, -20f);
        rect.sizeDelta = new Vector2(600f, 60f);
        counter.color = Color.black;

        var pause = Panel(canvas, "PausePanel");
        Label(pause, "PAUSE", 70);
        Button(pause, "Resume", ui.Resume);
        Button(pause, "Restart", ui.Restart);
        Button(pause, "Main menu", ui.MainMenu);

        var finish = Panel(canvas, "FinishPanel");
        var result = Label(finish, "FINISH!", 55);
        result.rectTransform.sizeDelta = new Vector2(700f, 180f);
        Button(finish, "Restart", ui.Restart);
        Button(finish, "Main menu", ui.MainMenu);

        pause.gameObject.SetActive(false);
        finish.gameObject.SetActive(false);

        Set(ui, "player", player);
        Set(ui, "counter", counter);
        Set(ui, "result", result);
        Set(ui, "pausePanel", pause.gameObject);
        Set(ui, "finishPanel", finish.gameObject);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Game.unity", true);
    }

    private static void BuildMenu()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var canvas = BuildCanvas();
        var menu = canvas.gameObject.AddComponent<Menu>();

        // Фон на весь екран
        var background = Rect(canvas, "Background");
        Stretch(background);
        background.gameObject.AddComponent<Image>().color = new Color(0.45f, 0.65f, 0.85f);

        var main = Panel(canvas, "MainPanel");
        Label(main, "SKI GAME", 90);
        Button(main, "Start", menu.StartButton);
        Button(main, "Settings", menu.SettingsButton);
        Button(main, "Exit", menu.ExitButton);

        var settings = Panel(canvas, "SettingsPanel");
        Label(settings, "Speed", 60);
        var slider = DefaultControls.CreateSlider(new DefaultControls.Resources()).GetComponent<Slider>();
        slider.transform.SetParent(settings, false);
        ((RectTransform)slider.transform).sizeDelta = new Vector2(500f, 40f);
        slider.minValue = 6f;
        slider.maxValue = 22f;
        UnityEventTools.AddPersistentListener(slider.onValueChanged, menu.SetSpeed);
        Button(settings, "Back", menu.BackButton);
        settings.gameObject.SetActive(false);

        Set(menu, "mainPanel", main.gameObject);
        Set(menu, "settingsPanel", settings.gameObject);
        Set(menu, "speedSlider", slider);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Menu.unity");
    }

    private static RectTransform BuildCanvas()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        return (RectTransform)go.transform;
    }

    private static RectTransform Rect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    private static RectTransform Panel(Transform parent, string name)
    {
        var panel = Rect(parent, name);
        Stretch(panel);
        panel.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.5f);
        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 25f;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        return panel;
    }

    private static TMP_Text Label(Transform parent, string text, float size)
    {
        var rect = Rect(parent, "Text");
        rect.sizeDelta = new Vector2(600f, 110f);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        return label;
    }

    private static void Button(Transform parent, string text, UnityAction action)
    {
        var rect = Rect(parent, text + "Button");
        rect.sizeDelta = new Vector2(420f, 90f);
        rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label(rect, text, 45);
        Stretch(label.rectTransform);
        label.color = Color.black;
        UnityEventTools.AddPersistentListener(button.onClick, action);
    }

    private static void Set(Object component, string field, Object value)
    {
        var serialized = new SerializedObject(component);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
