using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Меню Tools > Lab 2 Setup: створює теги, спрайти та об'єкти для лаби 2
public static class Lab2Setup
{
    [MenuItem("Tools/Lab 2 Setup")]
    private static void Build()
    {
        var player = Object.FindAnyObjectByType<Movement>();
        if (player == null)
        {
            Debug.LogError("На відкритій сцені немає об'єкта зі скриптом Movement. Відкрийте SampleScene.");
            return;
        }

        AddTag("DeliveryItem");
        AddTag("DeliveryZone");
        AddTag("SpeedBoost");

        Sprite square = MakeSprite("Square", false);
        Sprite circle = MakeSprite("Circle", true);

        SetupPlayer(player.gameObject);

        var old = GameObject.Find("Lab2_Level");
        if (old != null) Object.DestroyImmediate(old);
        var level = new GameObject("Lab2_Level").transform;

        Vector2 c = player.transform.position;

        // Зона доставки
        var zone = Make(level, "DeliveryZone", square, c + new Vector2(10, 0), new Vector2(3, 3),
            new Color(0.2f, 0.8f, 0.3f, 0.5f), -5);
        zone.tag = "DeliveryZone";
        zone.AddComponent<BoxCollider2D>().isTrigger = true;

        // Вантажі
        Vector2[] items = { new Vector2(-9, 4), new Vector2(0, -7), new Vector2(-8, -5) };
        foreach (var p in items)
        {
            var item = Make(level, "DeliveryItem", circle, c + p, Vector2.one, Color.yellow, 1);
            item.tag = "DeliveryItem";
            item.AddComponent<CircleCollider2D>().isTrigger = true;
        }

        // Прискорювачі
        Vector2[] boosts = { new Vector2(4, 4), new Vector2(-4, -2), new Vector2(6, -5) };
        foreach (var p in boosts)
        {
            var boost = Make(level, "SpeedBoost", circle, c + p, new Vector2(0.6f, 0.6f), Color.cyan, 1);
            boost.tag = "SpeedBoost";
            boost.AddComponent<CircleCollider2D>().isTrigger = true;
        }

        // Стіни навколо поля та дві перешкоди
        Wall(level, square, c + new Vector2(0, 10), new Vector2(29, 1));
        Wall(level, square, c + new Vector2(0, -10), new Vector2(29, 1));
        Wall(level, square, c + new Vector2(-14, 0), new Vector2(1, 21));
        Wall(level, square, c + new Vector2(14, 0), new Vector2(1, 21));
        Wall(level, square, c + new Vector2(5, 1), new Vector2(1, 4));
        Wall(level, square, c + new Vector2(-5, 3), new Vector2(4, 1));

        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        EditorSceneManager.SaveScene(player.gameObject.scene);
        Debug.Log("Лабу 2 налаштовано. Натисніть Play.");
    }

    private static void SetupPlayer(GameObject player)
    {
        Transform t = player.transform;
        t.rotation = Quaternion.identity;
        t.localScale = Vector3.one;

        // Підганяємо колайдер під усі спрайти персонажа
        var renderers = player.GetComponentsInChildren<SpriteRenderer>();
        var box = player.GetComponent<BoxCollider2D>();
        if (renderers.Length > 0 && box != null)
        {
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            box.offset = t.InverseTransformPoint(b.center);
            box.size = b.size;
        }

        // Зменшуємо персонажа, щоб він поміщався на сцені
        t.localScale = new Vector3(0.3f, 0.3f, 1f);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearDamping = 5f;
            rb.angularDamping = 5f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            EditorUtility.SetDirty(rb);
        }

        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        if (box != null) EditorUtility.SetDirty(box);
    }

    private static GameObject Make(Transform parent, string name, Sprite sprite, Vector2 pos,
        Vector2 scale, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return go;
    }

    private static void Wall(Transform parent, Sprite sprite, Vector2 pos, Vector2 scale)
    {
        Make(parent, "Wall", sprite, pos, scale, Color.gray, 0).AddComponent<BoxCollider2D>();
    }

    private static Sprite MakeSprite(string name, bool round)
    {
        string path = "Assets/Sprites/" + name + ".png";
        if (!File.Exists(path))
        {
            Directory.CreateDirectory("Assets/Sprites");
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float dx = x + 0.5f - size / 2f, dy = y + 0.5f - size / 2f;
                bool inside = !round || dx * dx + dy * dy <= size * size / 4f;
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = size;
            importer.SaveAndReimport();
        }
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
