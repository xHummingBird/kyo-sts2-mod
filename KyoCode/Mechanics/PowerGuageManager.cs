using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using Kyo.KyoCode.Relics;

namespace Kyo.KyoCode.Mechanics;

public static class PowerGaugeManager
{
    private static KyoRelicBase? FindKyoRelic(Player player)
    {
        return player.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();
    }

    public static int GetPower(Player player)
    {
        return FindKyoRelic(player)?.PowerLevel ?? 0;
    }

    public static bool IsFull(Player player)
    {
        KyoRelicBase? relic = FindKyoRelic(player);

        return relic != null && relic.PowerLevel >= relic.MaxPowerLevel;
    }

    public static void Reset(Player player)
    {
        FindKyoRelic(player)?.SetCombo(0);
    }

    public static void GainPower(Player player, int amount)
    {
        FindKyoRelic(player)?.GainPowerLevel(amount);
    }
}
