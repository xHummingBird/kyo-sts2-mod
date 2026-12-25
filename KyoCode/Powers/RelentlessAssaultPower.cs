using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Hooks;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Powers;

public class RelentlessAssaultPower :
    KyoPower,
    IModifyResourceCostInCombat<PowerGauge>
{
    private class Data
    {
        public int CardsPlayedThisTurn;
    }

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (ShouldSkip(card))
            return false;

        modifiedCost = 0;
        return true;
    }

    public override bool TryModifyStarCost(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (ShouldSkip(card))
            return false;

        modifiedCost = 0;
        return true;
    }

    public decimal ModifyResourceCostInCombat(
        CardModel card,
        PowerGauge resource,
        decimal originalCost)
    {
        return ShouldSkip(card) ? originalCost : 0;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner &&
            !cardPlay.IsAutoPlay &&
            cardPlay.IsLastInSeries)
        {
            GetInternalData<Data>().CardsPlayedThisTurn++;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (participants.Contains(Owner))
        {
            GetInternalData<Data>().CardsPlayedThisTurn = 0;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeApplied(
        Creature target,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        HideTemporaryZeroCostVisual();
        return Task.CompletedTask;
    }

    public override Task BeforePowerAmountChanged(
        PowerModel power,
        decimal amount,
        Creature target,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power == this)
            HideTemporaryZeroCostVisual();

        return Task.CompletedTask;
    }

    private bool ShouldSkip(CardModel card)
    {
        if (card.Owner.Creature != Owner)
            return true;

        if (card.Pile?.Type != PileType.Hand &&
            card.Pile?.Type != PileType.Play)
        {
            return true;
        }

        return GetInternalData<Data>().CardsPlayedThisTurn >= Amount;
    }

    private void HideTemporaryZeroCostVisual()
    {
        GetInternalData<Data>().CardsPlayedThisTurn =
            999999999;
    }
}