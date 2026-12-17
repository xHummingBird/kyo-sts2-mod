using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Kyo.KyoCode.Powers;

namespace Kyo.KyoCode.Relics;

public abstract class KyoRelicBase : KyoRelic
{
    private bool _comboIncreasedThisTurn;

    [SavedProperty]
    public int StoredCombo { get; internal set; }

    public virtual int MaxCombo => 100;

    protected virtual int StartingCombo => 0;

    protected virtual int ComboPerPowerLevel => 5;

    public int PowerLevel => Math.Clamp(StoredCombo / ComboPerPowerLevel, 0, MaxPowerLevel);

    public virtual int MaxPowerLevel => MaxCombo / ComboPerPowerLevel;

    public override Task BeforeCombatStart()
    {
        StoredCombo = 0;
        _comboIncreasedThisTurn = false;

        if (StartingCombo > 0)
            GainCombo(StartingCombo, countsForTurnCheck: false);

        return Task.CompletedTask;
    }

    public override Task AfterCombatVictory(CombatRoom room)
    {
        StoredCombo = 0;
        _comboIncreasedThisTurn = false;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!CombatManager.Instance.IsInProgress)
            return;

        CardModel card = cardPlay.Card;

        if (card.Owner != base.Owner)
            return;

        int comboGain = GetComboGainFromCard(card);

        if (comboGain > 0)
        {
            comboGain = ModifyComboGain(card, comboGain);
        }

        if (comboGain > 0)
        {
            GainCombo(comboGain);
        }

        await SyncPowerGauge(choiceContext);
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != base.Owner.Creature.Side)
            return;

        _comboIncreasedThisTurn = false;

        await SyncPowerGauge(null);
    }

    private int GetComboGainFromCard(CardModel card)
    {
        if (card.Type != CardType.Attack)
            return 0;

        int hits = TryGetHitCountFromCard(card) ?? 1;

        return Math.Max(1, hits);
    }

    /*
     * Lets future relics modify combo gain.
     * Only called when the base combo gain is greater than 0, so Skills and Powers never gain combo here.
     */
    protected virtual int ModifyComboGain(CardModel card, int amount)
    {
        return amount;
    }

    private static int? TryGetHitCountFromCard(CardModel card)
    {
        object? dynamicVars = GetPropertyValue(card, "DynamicVars");

        if (dynamicVars == null)
            return null;

        object? hitCountVar = GetPropertyValue(dynamicVars, "HitCount");

        if (hitCountVar == null)
            return null;

        return GetPropertyValue(hitCountVar, "IntValue") is int value ? value : null;
    }

    private static object? GetPropertyValue(object instance, string propertyName)
    {
        return instance.GetType()
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?.GetValue(instance);
    }

    private async Task SyncPowerGauge(PlayerChoiceContext? choiceContext)
    {
        Creature creature = base.Owner.Creature;

        int currentPower = creature.GetPowerAmount<PowerGaugePower>();
        int targetPower = PowerLevel;

        if (targetPower > currentPower)
        {
            await PowerCmd.Apply<PowerGaugePower>(
                choiceContext ?? new ThrowingPlayerChoiceContext(),
                creature,
                targetPower - currentPower,
                creature,
                null);
        }
    }

    public void GainCombo(int amount)
    {
        GainCombo(amount, countsForTurnCheck: true);
    }

    public void GainCombo(int amount, bool countsForTurnCheck)
    {
        if (amount <= 0)
            return;

        StoredCombo = Math.Clamp(StoredCombo + amount, 0, MaxCombo);

        if (countsForTurnCheck)
            _comboIncreasedThisTurn = true;
    }

    public void GainPowerLevel(int amount)
    {
        GainCombo(amount * ComboPerPowerLevel);
    }

    public void SetCombo(int amount)
    {
        StoredCombo = Math.Clamp(amount, 0, MaxCombo);
    }

    public int SpendAllCombo()
    {
        int spent = StoredCombo;

        StoredCombo = 0;

        return spent;
    }

    public bool HasCombo(int amount)
    {
        return StoredCombo >= amount;
    }

    public bool HasPowerLevel(int amount)
    {
        return PowerLevel >= amount;
    }
}
