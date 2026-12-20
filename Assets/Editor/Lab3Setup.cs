using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

// Меню Tools > Lab 3 Setup: створює сцену Lab3 з трасою, лижником, предметами та фінішем
public static class Lab3Setup
{
    private const string ScenePath = "Assets/Scenes/Lab3.unity";

    [MenuItem("Tools/Lab 3 Setup")]
    private static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Lab 3", "Сцена Lab3 вже є. Перезаписати?", "Так", "Ні")) return;

        if (InputSystem.actions == null)
            InputSystem.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                "Assets/Settings/InputSystem_Actions.inputactions");

        AddTag("Collectible");
        Sprite square = MakeSprite("Square", false);
        Sprite circle = MakeSprite("Circle", true);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        SurfaceEffector2D effector = BuildGround();

        // Гравець
        var player = new GameObject("Player");
        player.transform.position = new Vector3(3f, 11f, 0f);
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2f;
        rb.angularDamping = 3f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var capsule = player.AddComponent<CapsuleCollider2D>();
        capsule.direction = CapsuleDirection2D.Horizontal;
        capsule.size = new Vector2(2f, 0.4f);

        Part(player, "Ski", square, new Vector2(0f, 0f), new Vector2(2f, 0.2f), Color.black);
        Part(player, "Body", square, new Vector2(0f, 0.7f), new Vector2(0.5f, 1f), Color.red);
        Part(player, "Head", circle, new Vector2(0f, 1.5f), new Vector2(0.6f, 0.6f), new Color(1f, 0.8f, 0.6f));

        var controller = player.AddComponent<PlayerController>();
        SetReference(controller, "ground", effector);

        // Колекційні предмети
        Vector2[] items =
        {
            new Vector2(15, 7.5f), new Vector2(28, 3.5f), new Vector2(38, 5.5f), new Vector2(52, -0.5f),
            new Vector2(68, -4.5f), new Vector2(78, -2.5f), new Vector2(95, -9.5f)
        };
        foreach (var p in items)
        {
            var item = Part(null, "Collectible", circle, p, new Vector2(0.8f, 0.8f), new Color(1f, 0.8f, 0f));
            item.tag = "Collectible";
            item.AddComponent<CircleCollider2D>().isTrigger = true;
        }

        // Фініш: висока лінія, яку неможливо перестрибнути
        var finish = Part(null, "Finish", square, new Vector2(112f, -4f), new Vector2(0.5f, 24f),
            new Color(0.1f, 0.8f, 0.2f, 0.7f));
        finish.tag = "Finish";
        finish.AddComponent<BoxCollider2D>().isTrigger = true;

        // Камера
        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.45f, 0.65f, 0.85f);
        cam.transform.position = new Vector3(3f, 11f, -10f);
        SetReference(cam.gameObject.AddComponent<CameraFollow>(), "target", player.transform);

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Лабу 3 налаштовано. Натисніть Play.");
    }

    private static SurfaceEffector2D BuildGround()
    {
        Vector2[] top =
        {
            new Vector2(-5, 11), new Vector2(3, 9), new Vector2(15, 6), new Vector2(28, 2),
            new Vector2(38, 4), new Vector2(52, -2), new Vector2(68, -6), new Vector2(78, -4),
            new Vector2(95, -11), new Vector2(115, -14), new Vector2(135, -14)
        };

        var ground = new GameObject("Ground");
        var shape = ground.AddComponent<SpriteShapeController>();
        shape.spriteShape = MakeShapeProfile();
        shape.colliderOffset = 0f;

        Spline spline = shape.spline;
        spline.Clear();
        for (int i = 0; i < top.Length; i++) spline.InsertPointAt(i, top[i]);
        spline.InsertPointAt(top.Length, new Vector3(135, -35));
        spline.InsertPointAt(top.Length + 1, new Vector3(-5, -35));
        spline.isOpenEnded = false;

        // Плавні вигини між точками
        for (int i = 1; i < top.Length - 1; i++)
        {
            Vector3 tangent = (top[i + 1] - top[i - 1]) / 6f;
            spline.SetTangentMode(i, ShapeTangentMode.Continuous);
            spline.SetLeftTangent(i, -tangent);
            spline.SetRightTangent(i, tangent);
        }

        var renderer = ground.GetComponent<SpriteShapeRenderer>();
        var material = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        renderer.sharedMaterials = new[] { material, material };
        renderer.sortingOrder = -5;

        var edge = ground.AddComponent<EdgeCollider2D>();
        edge.usedByEffector = true;
        var effector = ground.AddComponent<SurfaceEffector2D>();
        effector.speed = 12f;

        shape.BakeCollider();
        return effector;
    }

    private static SpriteShape MakeShapeProfile()
    {
        const string texturePath = "Assets/Sprites/Snow.png";
        const string profilePath = "Assets/Sprites/SnowShape.asset";

        if (!File.Exists(texturePath))
        {
            var tex = new Texture2D(64, 64);
            for (int x = 0; x < 64; x++)
            for (int y = 0; y < 64; y++) tex.SetPixel(x, y, new Color(0.95f, 0.97f, 1f));
            File.WriteAllBytes(texturePath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(texturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
        }

        var profile = AssetDatabase.LoadAssetAtPath<SpriteShape>(profilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<SpriteShape>();
            profile.fillTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            profile.angleRanges = new List<AngleRange>();
            AssetDatabase.CreateAsset(profile, profilePath);
        }
        return profile;
    }

    private static GameObject Part(GameObject parent, string name, Sprite sprite, Vector2 position,
        Vector2 scale, Color color)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = position;
        go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        return go;
    }

    private static void SetReference(Object component, string field, Object value)
    {
        var serialized = new SerializedObject(component);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Sprite MakeSprite(string name, bool round)
    {
        string path = "Assets/Sprites/" + name + ".png";
        if (!File.Exists(path))
        {
            Directory.CreateDirectory("Assets/Sprites");
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int x = 0; x < 64; x++)
            for (int y = 0; y < 64; y++)
            {
                float dx = x - 31.5f, dy = y - 31.5f;
                tex.SetPixel(x, y, !round || dx * dx + dy * dy <= 1024f ? Color.white : Color.clear);
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64;
            importer.SaveAndReimport();
        }
        Directory.CreateDirectory("Assets/Sprites");
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void AddTag(string tag)
    {
        var manager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = manager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        manager.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }
}
