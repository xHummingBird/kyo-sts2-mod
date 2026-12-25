using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Common;

public class ComboAab() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move),
        new HitCountVar(3),
        new IntVar("PowerGauge", 1)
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
            
            await WaitUntil(timer, 200);
            AudioHelper.PlayRandomBodyGa1();
            relic.BodyGa = 1;
            kyo.PlayAnimation(
                creature,
                "aragami");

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
                            await WaitUntil(timer, 350);

                            SfxCmd.Play(
                                "res://Kyo/sfx/punch_hit_1.ogg",
                                0.8f);
                            break;

                        case 2:
                            await WaitUntil(timer, 450);

                            kyo.PlayAnimation(
                                creature,
                                "konokizu");

                            await WaitUntil(timer, 600);

                            SfxCmd.Play(
                                "res://Kyo/sfx/punch_hit_2.ogg",
                                0.8f);
                            break;

                        case 3:
                            await WaitUntil(timer, 700);
                            AudioHelper.PlayRandomBodyGa2();
                            relic.BodyGa = 0;
                            kyo.PlayAnimation(
                                creature,
                                "yanosabi");

                            await WaitUntil(timer, 900);

                            SfxCmd.Play(
                                "res://Kyo/sfx/punch_hit_3.ogg",
                                0.8f);
                            break;
                    }

                    if (currentTarget != null)
                    {
                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            "hit");
                    }
                })
                .Execute(choiceContext);

            // 1100ms: Finish.
            await WaitUntil(timer, 1100);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);
        }

        // Gain 1 Power Gauge after attacking.
        await PowerGaugeManager.GainPowerGaugeAsync(
            Owner,
            DynamicVars["PowerGauge"].IntValue);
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