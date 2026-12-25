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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class AnvilSlam() : KyoCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy),
    IStarter
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move),
        new PowerVar<FreeAttackPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboStarterPower>(),
        HoverTipFactory.FromPower<FreeAttackPower>()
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

            // ANVIL SLAM ANIMATION
            kyo.PlayAnimation(
                creature,
                "anvil_slam",
                forceRestart: true);

            // STRIKE BODY GA LOGIC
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

            // HIT AT 100MS
            await Task.Delay(100);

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
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .Execute(choiceContext);
        }

        // NEXT ATTACK COSTS 0
        await PowerCmd.Apply<FreeAttackPower>(
            choiceContext,
            creature,
            DynamicVars["FreeAttackPower"].BaseValue,
            creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}