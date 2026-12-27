using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Common;

public class IssetsuSeoiNage() : KyoCard(
    2,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<WeakPower>(1),
        new PowerVar<VulnerablePower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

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

            var timer = Stopwatch.StartNew();

            // START ANIMATION
            kyo.PlayAnimation(
                creature,
                "seoi",
                forceRestart: true);

            // BODY GA / RANDOM ATTACK
            var relic = Owner.Relics
                .OfType<KyoRelicBase>()
                .FirstOrDefault();

            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else
            {
                AudioHelper.PlayRandomAttack();
            }

            // HIT AT 50MS
            await WaitUntil(timer, 50);

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            SfxCmd.Play(
                "res://Kyo/sfx/punch_hit_1.ogg",
                0.7f);

            await CommonActions.CardAttack(this, play)
                .WithHitFx(null)
                .Execute(choiceContext);

            // APPLY WEAK DURING REMAINING ANIMATION
            if (play.Target.IsAlive)
            {
                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    play.Target,
                    DynamicVars["WeakPower"].BaseValue,
                    creature,
                    this);
            }

            // FINISH AT 400MS
            await WaitUntil(timer, 400);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .Execute(choiceContext);

            if (play.Target != null && play.Target.IsAlive)
            {
                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    play.Target,
                    DynamicVars.Weak.BaseValue,
                    creature,
                    this);
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    play.Target,
                    DynamicVars.Vulnerable.BaseValue,
                    creature, this
                );
            }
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
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}