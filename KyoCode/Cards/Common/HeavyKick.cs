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

namespace Kyo.KyoCode.Cards.Common;

public class HeavyKick() : KyoCard(
    2,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy),
    IFollowUp
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ComboFollowUpPower>(),
        KyoStaticHoverTips.ComboHits
    ];

    private KyoRelicBase? Relic =>
        Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

    protected override bool ShouldGlowGoldInternal =>
        Relic?.StoredCombo >= 10 ||
        Owner.Creature.HasPower<ComboStarterPower>();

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

            // HEAVY KICK ANIMATION
            kyo.PlayAnimation(
                creature,
                "heavy_kick");

            // BODY GA: PHRASE INSTEAD
            var relic = Relic;

            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomPhrase();
                relic.BodyGa = 0;
            }
            else AudioHelper.PlayRandomAttack();
            
            await Task.Delay(150);

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            SfxCmd.Play(
                "res://Kyo/sfx/kick_hit.ogg",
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
        if ( Relic?.StoredCombo >= 10 ||
             Owner.Creature.HasPower<ComboStarterPower>())
            await PowerCmd.Apply<EnergyNextTurnPower>(
                choiceContext,
                creature,
                2,
                creature,
                this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}