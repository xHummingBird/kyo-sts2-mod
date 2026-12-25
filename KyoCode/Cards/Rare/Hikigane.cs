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
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class Hikigane() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy), IStarter
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new PowerVar<VulnerablePower>(1),
        new PowerVar<WeakPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboStarterPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            await kyo.KyoDashTo(
                creature,
                play.Target);

            var timer = Stopwatch.StartNew();

            kyo.PlayAnimation(
                creature,
                "hikigane",
                forceRestart: true);

            var relic = Owner.Relics
                .OfType<KyoRelicBase>()
                .FirstOrDefault();

            if (relic != null)
            {
                if (relic.BodyGa == 0)
                {
                    AudioHelper.PlayRandomBodyGa1();
                    relic.BodyGa = 1;
                }
                else
                {
                    AudioHelper.PlayRandomBodyGa2();
                }
            }

            // HIT AT 200MS
            await WaitUntil(timer, 200);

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

            if (play.Target.IsAlive)
            {
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    play.Target,
                    DynamicVars.Vulnerable.BaseValue,
                    creature,
                    this);

                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    play.Target,
                    DynamicVars.Weak.BaseValue,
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
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    play.Target,
                    DynamicVars["VulnerablePower"].BaseValue,
                    creature,
                    this);

                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    play.Target,
                    DynamicVars["WeakPower"].BaseValue,
                    creature,
                    this);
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
        AddKeyword(CardKeyword.Innate);
    }
}