using System;
using System.IO;
using UnityEngine;

// Система збережень: JsonUtility + Application.persistentDataPath
public static class SaveSystem
{
    private static SaveData data;

    private static string FilePath =>
        System.IO.Path.Combine(Application.persistentDataPath, "save.json");

    public static SaveData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearCache() => data = null;

    public static void Load()
    {
        data = null;
        try
        {
            if (File.Exists(FilePath))
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Не вдалося прочитати збереження: " + e.Message);
        }
        if (data == null) data = new SaveData();
    }

    public static void Save()
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true));
    }

    public static int GetLevel(string id)
    {
        foreach (var u in Data.upgrades)
            if (u.id == id) return u.level;
        return 0;
    }

    public static void SetLevel(string id, int level)
    {
        foreach (var u in Data.upgrades)
        {
            if (u.id == id)
            {
                u.level = level;
                Save();
                return;
            }
        }
        Data.upgrades.Add(new UpgradeLevel { id = id, level = level });
        Save();
    }

    public static void AddCoins(int amount)
    {
        Data.coins += amount;
        Save();
    }

    public static void Reset()
    {
        data = new SaveData();
        Save();
    }
}
