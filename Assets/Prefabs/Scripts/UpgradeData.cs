using UnityEngine;

public enum UpgradeType
{
    StartSpeed,
    MaxSpeed,
    Torque,
    PickupRadius
}

// Лаба 5: Scriptable Object однієї пасивної прокачки
[CreateAssetMenu(fileName = "Upgrade", menuName = "Game Data/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string id;
    public string displayName;
    public string description;
    public UpgradeType type;
    public int maxLevel = 5;
    public int baseCost = 3;
    public int costStep = 3;
    public float valuePerLevel = 1f;
}
