using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Kyo.KyoCode.Cards.Basic;
using Kyo.KyoCode.Cards.Common;
using Kyo.KyoCode.Cards.Rare;
using Kyo.KyoCode.Cards.Uncommon;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Relics;

public abstract class KyoRelicBase : KyoRelic
{
    [SavedProperty]
    public int StoredCombo { get; internal set; }

    public virtual int MaxCombo => 999;

    protected virtual int StartingCombo => 0;
    
    protected virtual int StartingPowerGauge => 2;
    
    private bool _resolveBodyGaAfterAttack;

    protected virtual int ComboPerPowerGauge => 5;

    public override bool ShowCounter =>
    CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => StoredCombo;

    // =============================================================
    // COMBO STATISTICS
    // =============================================================

    public int ComboPlayedThisTurn { get; private set; }
    
    public int StrikeSequence { get; private set; } = 0;
    public int BodyGa { get; set; } = 0;

    public int ComboPlayedThisCombat { get; private set; }

    public bool HasComboPlayedThisTurn => ComboPlayedThisTurn > 0;

    public bool HasComboPlayedThisCombat => ComboPlayedThisCombat > 0;

    // =============================================================
    // COMBAT START / END
    // =============================================================

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner != Owner)
            return false;

        if (card.Pile?.Type != PileType.Hand &&
            card.Pile?.Type != PileType.Play)
            return false;

        bool isFree = card switch
        {
            ShikiKai =>
                StoredCombo >= 20 ||
                Owner.Creature.HasPower<ComboStarterPower>(),

            NarakuOtoshi =>
                HasComboPlayedThisTurn,

            _ => false
        };

        if (!isFree)
            return false;

        modifiedCost = 0;
        return true;
    }
    
    public override Task BeforeCombatStart()
    {
        SetCombo(0);
        StrikeSequence = 0;
        BodyGa = 0;
        ComboPlayedThisTurn = 0;
        ComboPlayedThisCombat = 0;
        _resolveBodyGaAfterAttack = false;

        if (StartingCombo > 0)
            GainCombo(StartingCombo);
        
        if (StartingPowerGauge > 0)
            GainPowerGauge(StartingPowerGauge);
        
        if (Owner.Character is Character.Kyo kyo)
        {
            kyo.ForgetCombatHomePosition();

            kyo.RememberCombatHomePosition(
                Owner.Creature,
                overwrite: true);
        }
        
        var room = Owner.RunState.CurrentRoom;

        if (!room.RoomType.IsCombatRoom())
            return Task.CompletedTask;
        
        if (!LocalContext.IsMe(Owner))
            return Task.CompletedTask;
        
        BattleTheme.Play(
            RunManager.Instance.NetService.NetId,
            Owner.RunState.CurrentActIndex + 1,
            room.RoomType);

        return Task.CompletedTask;
    }
    
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner ||
            cardPlay.Card.Type != CardType.Attack)
        {
            return Task.CompletedTask;
        }

        _resolveBodyGaAfterAttack = BodyGa == 1;

        return Task.CompletedTask;
    }
    
    public override Task AfterCombatVictory(CombatRoom room)
    {
        SetCombo(0);

        ComboPlayedThisTurn = 0;
        ComboPlayedThisCombat = 0;
        
        Creature? creature = Owner?.Creature;
    
        if (creature == null)
            return Task.CompletedTask;
        
        if (!LocalContext.IsMe(creature))
            return Task.CompletedTask;
        
        bool isBoss =
            room.RoomType == RoomType.Boss;
        
        BattleTheme.PlayVictoryFanfare(
            RunManager.Instance.NetService.NetId,
            isBoss);

        return Task.CompletedTask;
    }

    // =============================================================
    // TURN START
    // =============================================================

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;

        ComboPlayedThisTurn = 0;
        BodyGa = 0;

        return Task.CompletedTask;
    }

    // =============================================================
    // TURN END
    // =============================================================

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != Owner.Creature.Side)
            return;
        
        Creature creature = Owner.Creature;
        
        if (!creature.IsDead &&
            Owner.Character is Character.Kyo kyo)
        {
            await kyo.ReturnToCombatHome(creature);
        }

        if (creature.HasPower<ComboExtensionPower>())
            return;

        var starterPower =
            creature.GetPower<ComboStarterPower>();

        if (starterPower != null)
            await PowerCmd.Remove(starterPower);

        var followUpPower =
            creature.GetPower<ComboFollowUpPower>();

        if (followUpPower != null)
            await PowerCmd.Remove(followUpPower);
    }

    // =============================================================
    // CARD PLAYED
    // =============================================================
    
    public async Task GainComboAsync(int amount)
    {
        if (amount <= 0)
            return;

        int previousCombo = StoredCombo;

        StoredCombo = Math.Clamp(
            StoredCombo + amount,
            0,
            MaxCombo);

        int previousThreshold =
            previousCombo / ComboPerPowerGauge;

        int currentThreshold =
            StoredCombo / ComboPerPowerGauge;

        int powerGained =
            currentThreshold - previousThreshold;

        if (powerGained > 0)
        {
            await PowerGaugeManager.GainPowerGaugeAsync(
                Owner,
                powerGained);
        }

        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!CombatManager.Instance.IsInProgress)
            return;

        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return;

        if (card is StrikeKyo)
        {
            StrikeSequence = (StrikeSequence + 1) % 3;
        }
        else
        {
            StrikeSequence = 0;
        }

        if (card.Type != CardType.Attack)
            return;
        
        if (_resolveBodyGaAfterAttack &&
            card.Type == CardType.Attack)
        {
            BodyGa = 0;
            _resolveBodyGaAfterAttack = false;
        }

        Creature creature = Owner.Creature;

        // =========================================================
        // COMBO GENERATION
        // =========================================================

        int comboGain = GetComboGainFromCard(card);

        if (comboGain > 0)
            comboGain = ModifyComboGain(card, comboGain);

        if (comboGain > 0)
            await GainComboAsync(comboGain);

        // =========================================================
        // EXISTING SEQUENCE POWERS
        // =========================================================

        var starterPower =
            creature.GetPower<ComboStarterPower>();

        var followUpPower =
            creature.GetPower<ComboFollowUpPower>();

        // =========================================================
        // SUCCESSFUL COMBO SEQUENCES
        // =========================================================

        int successfulCombos = 0;

        if (card is IFollowUp && starterPower != null)
        {
            successfulCombos++;
            GainCombo(2);
        }

        if (card is IFinisher)
        {
            if (starterPower != null)
            {
                successfulCombos++;
                GainCombo(2);
            }

            if (followUpPower != null)
            {
                successfulCombos++;
                GainCombo(2);
            }
        }

        if (successfulCombos > 0)
        {
            if (ComboPlayedThisTurn == 0)
            {
                int geShikiAmount =
                    creature.GetPowerAmount<GeShikiTechniquePower>();

                if (geShikiAmount > 0)
                {
                    PlayerCmd.GainEnergy(
                        geShikiAmount,
                        Owner);
                }
            }
            ComboPlayedThisTurn += successfulCombos;
            ComboPlayedThisCombat += successfulCombos;
            var headband = Owner.GetRelic<KyosHeadband>();

            if (headband != null)
            {
                headband.Flash();

                await CreatureCmd.GainBlock(
                    Owner.Creature,
                    5,
                    ValueProp.Unpowered,
                    null);
            }
            
            var motorcycleKey = Owner.GetRelic<MotorcycleKey>();

            if (motorcycleKey != null)
            {
                motorcycleKey.Flash();

                await PowerCmd.Apply<VigorPower>(
                    choiceContext,
                    creature,
                    3,
                    creature,
                    null);
            }


            int leadGuitarist =
                creature.GetPowerAmount<LeadGuitaristPower>();

            if (leadGuitarist > 0)
            {
                await PowerCmd.Apply<StrengthPower>(
                    choiceContext,
                    creature,
                    leadGuitarist * successfulCombos,
                    creature,
                    null);
            }
        }

        // =========================================================
        // STARTER
        // =========================================================

        if (card is IStarter)
        {
            if (followUpPower != null)
                await PowerCmd.Remove(followUpPower);

            if (starterPower == null)
            {
                await PowerCmd.Apply<ComboStarterPower>(
                    choiceContext,
                    creature,
                    1,
                    creature,
                    card,
                    true);
            }

            return;
        }

        // =========================================================
        // FOLLOW-UP
        // =========================================================

        if (card is IFollowUp)
        {
            if (starterPower != null)
                await PowerCmd.Remove(starterPower);

            if (followUpPower == null)
            {
                await PowerCmd.Apply<ComboFollowUpPower>(
                    choiceContext,
                    creature,
                    1,
                    creature,
                    card,
                    true);
            }

            return;
        }

        // =========================================================
        // FINISHER / OTHER ATTACKS
        // =========================================================

        if (starterPower != null)
            await PowerCmd.Remove(starterPower);

        if (followUpPower != null)
            await PowerCmd.Remove(followUpPower);
    }

    // =============================================================
    // COMBO GENERATION HELPERS
    // =============================================================

    private int GetComboGainFromCard(CardModel card)
    {
        if (card.Type != CardType.Attack)
            return 0;

        int hits = TryGetHitCountFromCard(card) ?? 1;

        return Math.Max(1, hits);
    }

    protected virtual int ModifyComboGain(
        CardModel card,
        int amount)
    {
        return amount;
    }

    private static int? TryGetHitCountFromCard(CardModel card)
    {
        object? dynamicVars =
            GetPropertyValue(card, "DynamicVars");

        if (dynamicVars == null)
            return null;

        object? hitCountVar =
            GetPropertyValue(dynamicVars, "HitCount");

        if (hitCountVar == null)
            return null;

        return GetPropertyValue(hitCountVar, "IntValue")
            is int value ? value : null;
    }

    private static object? GetPropertyValue(
        object instance,
        string propertyName)
    {
        try
        {
            PropertyInfo? property = instance
                .GetType()
                .GetProperty(
                    propertyName,
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic);

            return property?.GetValue(instance);
        }
        catch
        {
            return null;
        }
    }

    // =============================================================
    // COMBO MANAGEMENT
    // =============================================================

    public void GainCombo(int amount)
    {
        if (amount <= 0)
            return;

        int previousCombo = StoredCombo;

        StoredCombo = Math.Clamp(
            StoredCombo + amount,
            0,
            MaxCombo);

        int previousThreshold =
            previousCombo / ComboPerPowerGauge;

        int currentThreshold =
            StoredCombo / ComboPerPowerGauge;

        int powerGained =
            currentThreshold - previousThreshold;

        if (powerGained > 0)
            GainPowerGauge(powerGained);

        InvokeDisplayAmountChanged();
    }

    protected virtual void GainPowerGauge(int amount)
    {
        PowerGaugeManager.GainPowerGauge(Owner, amount);
    }

    public void SetCombo(int amount)
    {
        StoredCombo = Math.Clamp(amount, 0, MaxCombo);
        InvokeDisplayAmountChanged();
    }

    public bool HasCombo(int amount)
    {
        return StoredCombo >= amount;
    }
}