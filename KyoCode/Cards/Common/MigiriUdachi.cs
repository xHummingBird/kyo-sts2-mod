using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

public class MigiriUgachi : KyoCard, IFinisher
{
    public MigiriUgachi() : base(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 1);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(13m, ValueProp.Move),
        new EnergyVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<EnergyNextTurnPower>()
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
                "migiri_ugachi");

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

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            SfxCmd.Play(
                "res://Kyo/sfx/punch_hit_2.ogg",
                0.8f);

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
        await PowerCmd.Apply<EnergyNextTurnPower>(
            choiceContext,
            creature,
            DynamicVars.Energy.BaseValue,
            creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}