using System;
using System.Collections.Generic;

// Дані, які записуються у JSON-файл
[Serializable]
public class SaveData
{
    public int coins;
    public int bestFlips;
    public List<UpgradeLevel> upgrades = new List<UpgradeLevel>();
}

[Serializable]
public class UpgradeLevel
{
    public string id;
    public int level;
}
