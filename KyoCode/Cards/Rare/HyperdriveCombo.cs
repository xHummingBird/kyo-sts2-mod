using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class HyperdriveCombo() : KyoCard(
    3,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4m, ValueProp.Move),
        new HitCountVar(4)
    ];

    // =============================================================
    // COST REDUCTION
    // =============================================================

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (IsClone)
            return Task.CompletedTask;

        int cardsPlayedThisTurn =
            CombatManager.Instance.History
                .CardPlaysFinished.Count(
                    entry =>
                        entry.CardPlay.Card.Owner == Owner &&
                        entry.HappenedThisTurn(CombatState));

        ReduceCostBy(cardsPlayedThisTurn);

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        ReduceCostBy(1);

        return Task.CompletedTask;
    }

    private void ReduceCostBy(int amount)
    {
        if (amount <= 0)
            return;

        EnergyCost.AddThisTurn(-amount);
    }

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        var relic = Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            await kyo.KyoDashTo(
                creature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 200f,
                forceMove: false,
                forceLeftSide: true);

            var timer = Stopwatch.StartNew();

            // BODY GA / VOICE
            if (relic?.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else
            {
                AudioHelper.PlayRandomMoero();
            }

            // ANIMATION
            kyo.PlayAnimation(
                creature,
                "hyperdrive");

            int hitIndex = 0;
            Creature? currentTarget = null;

            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    currentTarget = target;
                    return null;
                })
                .BeforeDamage(async () =>
                {
                    hitIndex++;

                    int hitTime = hitIndex switch
                    {
                        1 => 167,
                        2 => 400,
                        3 => 750,
                        4 => 850,
                        _ => 850
                    };

                    await WaitUntil(timer, hitTime);

                    SfxCmd.Play(
                        "res://Kyo/sfx/fire_hit1.ogg",
                        0.7f);

                    if (currentTarget != null)
                    {
                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            "hit");

                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            hitIndex % 2 == 1
                                ? "bodega_a"
                                : "bodega_b");
                    }
                })
                .Execute(choiceContext);

            // ANIMATION ENDS AT 1400MS
            await WaitUntil(timer, 1400);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);
        }
    }

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
    }
}