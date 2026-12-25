using System.Collections.Generic;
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
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Rare;

public class Dokugami() : KyoCard(
    0,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy),
    IStarter
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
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

            // START DOKUGAMI
            kyo.PlayAnimation(
                creature,
                "dokugami");

            // VOICE IMMEDIATELY AFTER ANIMATION START
            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else
            {
                AudioHelper.PlayRandomPhrase();
            }

            // HIT AT 167MS
            await Task.Delay(167);

            SfxCmd.Play(
                "res://Kyo/sfx/fire_hit1.ogg",
                0.6f);

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "bodega_a");

            await CommonActions.CardAttack(
                    this,
                    play)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .Execute(choiceContext);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play)
                .Execute(choiceContext);
        }

        // TRIGGER EXISTING BURN
        if (play.Target != null)
        {
            var burn =
                play.Target.GetPower<BurnPower>();

            if (burn != null && burn.Amount > 0)
            {
                await burn.Trigger();
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}