using System;
using BaseLib.Abstracts;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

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

    public static int GetPowerGaugeCost(CardModel card, int baseCost)
    {
        if (card is not IFinisher || card.Owner == null)
            return baseCost;

        var creature = card.Owner.Creature;
        bool discounted = creature.HasPower<ComboStarterPower>()
            || creature.HasPower<ComboFollowUpPower>();

        return discounted ? Math.Max(0, baseCost - 1) : baseCost;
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
    
    public static async Task GainPowerGaugeAsync(
        Player player,
        int amount)
    {
        if (amount <= 0 || player.PlayerCombatState == null)
            return;

        var resource =
            CustomResources<PowerGauge>.Get(
                player.PlayerCombatState);

        int actualGain = Math.Min(
            amount,
            MaxPowerGauge - resource.Amount);

        if (actualGain <= 0)
            return;

        resource.ModifyAmount(actualGain);

        var fistPower =
            player.Creature.GetPower<FistOfTheKusanagiPower>();

        if (fistPower != null)
        {
            await fistPower.OnPowerGaugeGained();
        }
    }
}