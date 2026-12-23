using System.Linq;
using UnityEngine;

// Доступ до всіх прокачок (лежать у Assets/Resources/Upgrades) і логіка покупки
public static class UpgradeLibrary
{
    private static UpgradeData[] all;

    public static UpgradeData[] All
    {
        get
        {
            if (all == null)
                all = Resources.LoadAll<UpgradeData>("Upgrades").OrderBy(u => u.name).ToArray();
            return all;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearCache() => all = null;

    public static int Level(UpgradeData u) => SaveSystem.GetLevel(u.id);

    public static int Cost(UpgradeData u) => u.baseCost + u.costStep * Level(u);

    // Сумарний бонус усіх прокачок певного типу
    public static float Bonus(UpgradeType type)
    {
        float sum = 0f;
        foreach (var u in All)
            if (u.type == type) sum += Level(u) * u.valuePerLevel;
        return sum;
    }

    public static bool TryBuy(UpgradeData u)
    {
        int level = Level(u);
        if (level >= u.maxLevel) return false;
        int cost = Cost(u);
        if (SaveSystem.Data.coins < cost) return false;

        SaveSystem.Data.coins -= cost;
        SaveSystem.SetLevel(u.id, level + 1);
        return true;
    }
}
