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

public class Aragami() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy), IStarter
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move),
        new PowerVar<BurnPower>(3)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboStarterPower>(),
        HoverTipFactory.FromPower<BurnPower>(),
    ];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        if (ownerCreature != null && Owner?.Character is Character.Kyo kyo)
        {
            await kyo.KyoDashTo(ownerCreature, play.Target);
            kyo.PlayAnimation(
                ownerCreature,
                "aragami",
                forceRestart: true);
            var relic = Owner.Relics
                .OfType<KyoRelicBase>()
                .FirstOrDefault();
            if (relic.BodyGa == 0)
            {
                AudioHelper.PlayRandomBodyGa1();
                relic.BodyGa = 1;
            }
            else
                AudioHelper.PlayRandomBodyGa2();
            await Task.Delay(200);
            kyo.PlayVfxOnTarget(play.Target, "res://Kyo/scenes/vfx.tscn", "hit");
            kyo.PlayVfxOnTarget(play.Target, "res://Kyo/scenes/vfx.tscn", "bodega_a");
            SfxCmd.Play("res://Kyo/sfx/fire_hit1.ogg", 0.6f);
        }
        await CommonActions.CardAttack(this, play)
            .WithHitFx(null)
            .Execute(choiceContext);
        await PowerCmd.Apply<BurnPower>(choiceContext, play.Target, DynamicVars["BurnPower"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["BurnPower"].UpgradeValueBy(1);
    }
}