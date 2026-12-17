using System;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;

namespace Kyo.KyoCode.Mechanics;

public static class PowerGaugeManager
{
    public const int MaxPowerGauge = 10;

    public static int GetPowerGauge(Player player)
    {
        if (player.PlayerCombatState == null)
            return 0;

        return CustomResources<PowerGauge>
            .Get(player.PlayerCombatState)
            .Amount;
    }

    public static void GainPowerGauge(Player player, int amount)
    {
        if (amount <= 0 || player.PlayerCombatState == null)
            return;

        var resource = CustomResources<PowerGauge>
            .Get(player.PlayerCombatState);

        int gain = Math.Min(
            amount,
            MaxPowerGauge - resource.Amount);

        if (gain > 0)
            resource.ModifyAmount(gain);
    }

    public static bool HasPowerGauge(Player player, int amount)
    {
        return GetPowerGauge(player) >= amount;
    }

    public static bool TrySpendPowerGauge(Player player, int amount)
    {
        if (amount <= 0 || !HasPowerGauge(player, amount))
            return false;

        CustomResources<PowerGauge>
            .Get(player.PlayerCombatState!)
            .ModifyAmount(-amount);

        return true;
    }

    public static void Reset(Player player)
    {
        if (player.PlayerCombatState == null)
            return;

        CustomResources<PowerGauge>
            .Get(player.PlayerCombatState)
            .ModifyAmount(-GetPowerGauge(player));
    }
}