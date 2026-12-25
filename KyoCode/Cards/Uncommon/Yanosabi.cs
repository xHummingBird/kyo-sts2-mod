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

namespace Kyo.KyoCode.Cards.Uncommon;

public class Yanosabi() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy),
    IFollowUp
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<BurnPower>(4)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboFollowUpPower>(),
        HoverTipFactory.FromPower<BurnPower>()
    ];

    private KyoRelicBase? Relic =>
        Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

    private bool CanApplyBurn =>
        Relic?.StoredCombo >= 20 ||
        Owner.Creature.HasPower<ComboStarterPower>();

    protected override bool ShouldGlowGoldInternal =>
        CanApplyBurn;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;
        var relic = Relic;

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

            // YANOSABI ANIMATION
            kyo.PlayAnimation(
                creature,
                "yanosabi");

            // BODY GA
            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else AudioHelper.PlayRandomPhrase();

            // HIT AT 200MS
            await Task.Delay(200);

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
                "bodega_b");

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

        // APPLY BURN IF COMBO REQUIREMENT IS MET
        if (CanApplyBurn && play.Target != null)
        {
            await PowerCmd.Apply<BurnPower>(
                choiceContext,
                play.Target,
                DynamicVars["BurnPower"].BaseValue,
                creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["BurnPower"].UpgradeValueBy(2);
    }
}