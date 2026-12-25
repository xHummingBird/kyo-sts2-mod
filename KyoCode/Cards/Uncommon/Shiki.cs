using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class Shiki() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy),
    IStarter
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4m, ValueProp.Move),
        new HitCountVar(2),
        new PowerVar<VigorPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboStarterPower>(),
        HoverTipFactory.FromPower<VigorPower>()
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
            // OPTIONAL DASH
            await kyo.KyoDashTo(
                creature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 200f,
                forceMove: false,
                forceLeftSide: true);

            // START SHIKI ANIMATION
            kyo.PlayAnimation(
                creature,
                "shiki",
                forceRestart: true);

            // BODY GA / RANDOM ATTACK
            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else
            {
                AudioHelper.PlayRandomAttack();
            }

            int hitIndex = 0;
            Creature? currentTarget = null;

            var timer = Stopwatch.StartNew();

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

                    await WaitUntil(
                        timer,
                        hitIndex == 1 ? 150 : 350);

                    if (currentTarget != null)
                    {
                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            "hit");
                    }

                    SfxCmd.Play(
                        "res://Kyo/sfx/kick_hit.ogg",
                        0.7f);
                })
                .Execute(choiceContext);

            await WaitUntil(timer, 600);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);
        }

        // GAIN VIGOR
        await PowerCmd.Apply<VigorPower>(
            choiceContext,
            creature,
            DynamicVars["VigorPower"].BaseValue,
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
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["VigorPower"].UpgradeValueBy(1);
    }
}