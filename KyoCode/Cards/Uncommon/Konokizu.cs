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

public class Konokizu() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy), IFollowUp
{
    protected override bool ShouldGlowGoldInternal => KyoEnhancementManager.MeetsComboRequirement(this, 20);
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8, ValueProp.Move),
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboFollowUpPower>(),
        HoverTipFactory.FromPower<BurnPower>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        bool enhanced = KyoEnhancementManager.MeetsComboRequirement(this, 10);
        var ownerCreature = Owner?.Creature;
        if (ownerCreature != null && Owner?.Character is Character.Kyo kyo)
        {
            await kyo.KyoDashTo(ownerCreature, play.Target);
            kyo.PlayAnimation(
                ownerCreature,
                "konokizu",
                forceRestart: true);
            var relic = Owner.Relics
                .OfType<KyoRelicBase>()
                .FirstOrDefault();
            if (relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else
                AudioHelper.PlayRandomPhrase();

            await Task.Delay(150);
            kyo.PlayVfxOnTarget(play.Target, "res://Kyo/scenes/vfx.tscn", "hit");
            kyo.PlayVfxOnTarget(play.Target, "res://Kyo/scenes/vfx.tscn", "bodega_b");
            SfxCmd.Play("res://Kyo/sfx/fire_hit1.ogg", 0.6f);
        }

        await CommonActions.CardAttack(this, play)
            .WithHitFx(null)
            .Execute(choiceContext);
        if (enhanced)
        {
            await PowerCmd.Apply<BurnPower>(choiceContext, play.Target, play.Target.GetPowerAmount<BurnPower>(), Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}