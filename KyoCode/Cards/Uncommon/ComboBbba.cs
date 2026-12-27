using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class ComboBbba : KyoCard
{
    public ComboBbba() : base(
        2,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 4);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move),
        new HitCountVar(4)
    ];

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
            var timer = Stopwatch.StartNew();

            await kyo.KyoDashTo(
                creature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 200f,
                forceMove: false,
                forceLeftSide: true);

            if (relic?.BodyGa != 1)
                AudioHelper.PlayRandomAttack();
            else AudioHelper.PlayRandomBodyGa2();

            kyo.PlayAnimation(
                creature,
                "bbba");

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

                    switch (hitIndex)
                    {
                        case 1:
                            await WaitUntil(timer, 100);
                            SfxCmd.Play(
                                "res://Kyo/sfx/kick_hit.ogg",
                                0.7f);
                            break;

                        case 2:
                            await WaitUntil(timer, 400);
                            SfxCmd.Play(
                                "res://Kyo/sfx/kick_hit.ogg",
                                0.7f);
                            break;

                        case 3:
                            await WaitUntil(timer, 717);
                            SfxCmd.Play(
                                "res://Kyo/sfx/kick_hit.ogg",
                                0.7f);
                            break;

                        case 4:
                            await WaitUntil(timer, 900);
                            AudioHelper.PlayRandomMoero();

                            await WaitUntil(timer, 1167);

                            SfxCmd.Play(
                                "res://Kyo/sfx/fire_hit1.ogg",
                                0.7f);
                            break;
                    }

                    if (currentTarget != null)
                    {
                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            "hit");

                        if (hitIndex == 4)
                        {
                            kyo.PlayVfxOnTarget(
                                currentTarget,
                                "res://Kyo/scenes/vfx.tscn",
                                "bodega_a");
                        }
                    }
                })
                .Execute(choiceContext);

            await WaitUntil(timer, 1300);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);
        }

        // NEXT SKILL COSTS 0
        await PowerCmd.Apply<FreeSkillPower>(
            choiceContext,
            creature,
            1,
            creature,
            this);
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