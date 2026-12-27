using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Common;

public class Nanase : KyoCard, IFinisher
{
    public Nanase() : base(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 2);
    }
    
    protected override bool ShouldGlowGoldInternal => KyoEnhancementManager.IsEnhanced(this);
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<WeakPower>()
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(13, ValueProp.Move),
        new PowerVar<WeakPower>(2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        if (ownerCreature != null && Owner?.Character is Character.Kyo kyo)
        {
            await kyo.KyoDashTo(ownerCreature, play.Target);
            kyo.PlayAnimation(
                ownerCreature,
                "nanase",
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
            SfxCmd.Play("res://Kyo/sfx/kick_hit.ogg", 0.7f);
        }
        await CommonActions.CardAttack(this, play)
            .WithHitFx(null)
            .Execute(choiceContext);
        await PowerCmd.Apply<WeakPower>(choiceContext, play.Target, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars.Weak.UpgradeValueBy(1);
    }
}