using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using Kyo.KyoCode.Relics;

namespace Kyo.KyoCode.Mechanics;

public static class ComboManager
{
    private static KyoRelicBase? FindKyoRelic(Player player)
    {
        return player.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();
    }

    public static int GetPower(Player player)
    {
        return FindKyoRelic(player)?.StoredCombo ?? 0;
    }

    public static void SetPower(Player player, int value)
    {
        FindKyoRelic(player)?.SetCombo(value);
    }

    public static void GainPower(Player player, int amount)
    {
        if (amount <= 0)
            return;

        SetPower(player, GetPower(player) + amount);
    }

    public static void LosePower(Player player, int amount)
    {
        if (amount <= 0)
            return;

        SetPower(player, GetPower(player) - amount);
    }

    public static bool IsFull(Player player)
    {
        KyoRelicBase? relic = FindKyoRelic(player);

        return relic != null && relic.StoredCombo >= relic.MaxCombo;
    }

    public static void Reset(Player player)
    {
        SetPower(player, 0);
    }
}
