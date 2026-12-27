using BaseLib.Abstracts;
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

namespace Kyo.KyoCode.Cards.Basic;

public class MigiriUdachi : KyoCard, IFinisher
{
    public MigiriUdachi() : base(
        1,
        CardType.Attack,
        CardRarity.Basic,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 2);
    }
    
    protected override bool ShouldGlowGoldInternal => KyoEnhancementManager.IsEnhanced(this);
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12m, ValueProp.Move),
        new PowerVar<BurnPower>(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<BurnPower>()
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

            // ANIMATION
            kyo.PlayAnimation(
                creature,
                "migiri_udachi");

            // BODY GA / RANDOM PHRASE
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
                AudioHelper.PlayRandomPhrase();
            }

            // IMPACT AT 150MS
            await Task.Delay(150);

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

            await CommonActions.CardAttack(this, play)
                .WithHitFx(null)
                .Execute(choiceContext);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .Execute(choiceContext);
        }

        // NEXT TURN ENERGY
        await PowerCmd.Apply<BurnPower>(
            choiceContext,
            play.Target,
            DynamicVars["BurnPower"].BaseValue,
            creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["BurnPower"].UpgradeValueBy(1);
    }
}