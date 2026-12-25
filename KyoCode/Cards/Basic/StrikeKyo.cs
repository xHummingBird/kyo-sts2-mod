using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Basic;

public class StrikeKyo() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Basic,
    TargetType.AnyEnemy
)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        if (ownerCreature != null && Owner?.Character is Character.Kyo kyo)
        {
            await kyo.KyoDashTo(ownerCreature, play.Target);
            var relic = Owner.Relics
                .OfType<KyoRelicBase>()
                .FirstOrDefault();

            int sequence = relic?.StrikeSequence ?? 0;

            string animation = sequence switch
            {
                0 => "aragami",
                1 => "konokizu",
                2 => "yanosabi",
                _ => "aragami"
            };
            
            string sound = sequence switch
            {
                0 => "res://Kyo/sfx/punch_hit_1.ogg",
                1 => "res://Kyo/sfx/punch_hit_2.ogg",
                _ => "res://Kyo/sfx/punch_hit_1.ogg"
            };

            kyo.PlayAnimation(
                ownerCreature,
                animation,
                forceRestart: true);
            if (relic.BodyGa == 0)
            {
                AudioHelper.PlayRandomBodyGa1();
                relic.BodyGa = 1;
            }
            else
                AudioHelper.PlayRandomBodyGa2();
            if (sequence == 1)
                await Task.Delay(150);
            else await Task.Delay(200);
            kyo.PlayVfxOnTarget(play.Target, "res://Kyo/scenes/vfx.tscn", "hit");
            SfxCmd.Play(sound, 0.8f);
        }
        await CommonActions.CardAttack(this, play)
            .WithHitFx(null)
            .Execute(choiceContext);
        
        }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
    

