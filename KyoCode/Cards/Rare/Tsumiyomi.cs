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

public class Tsumiyomi() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy), IFollowUp
{
    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.MeetsComboRequirement(this, 10);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move),
        new PowerVar<TsumiyomiPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboFollowUpPower>(),
        HoverTipFactory.FromPower<BurnPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // CHECK BEFORE ATTACKING
        bool enhanced =
            KyoEnhancementManager.MeetsComboRequirement(
                this,
                10);

        var creature = Owner.Creature;

        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            // OPTIONAL DASH
            await kyo.KyoDashTo(
                creature,
                play.Target);

            // TSUMIYOMI ANIMATION
            kyo.PlayAnimation(
                creature,
                "tsumiyomi",
                forceRestart: true);

            // BODY GA / PHRASE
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

            // HIT AT 150MS
            await Task.Delay(150);

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "bodega_b");

            SfxCmd.Play(
                "res://Kyo/sfx/fire_hit1.ogg",
                0.6f);
        }

        // DAMAGE
        await CommonActions.CardAttack(this, play)
            .WithHitFx(null)
            .Execute(choiceContext);

        // ENHANCED EFFECT
        if (enhanced &&
            play.Target != null &&
            play.Target.IsAlive)
        {
            await PowerCmd.Apply<TsumiyomiPower>(
                choiceContext,
                play.Target,
                DynamicVars["TsumiyomiPower"].BaseValue,
                creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["TsumiyomiPower"].UpgradeValueBy(1);
    }
}