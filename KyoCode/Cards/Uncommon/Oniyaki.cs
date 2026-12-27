using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class Oniyaki : KyoCard, IFinisher
{
    public Oniyaki() : base(
        1,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 3);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new HitCountVar(2)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.IsEnhanced(this);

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

        var relic = Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

        bool hasBurn =
            play.Target?.HasPower<BurnPower>() == true;

        int hitCount =
            DynamicVars["HitCount"].IntValue +
            (hasBurn ? 1 : 0);

        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            await kyo.KyoDashTo(
                creature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 200f,
                forceMove: false,
                forceLeftSide: true);

            // START ANIMATION TIMELINE
            var timer = Stopwatch.StartNew();

            if (relic?.BodyGa != 1)
            {
                AudioHelper.PlayRandomMoero();
            }
            else
            {
                AudioHelper.PlayRandomBodyGa2();
            }

            kyo.PlayAnimation(
                creature,
                "oniyaki");

            int hitIndex = 0;
            Creature? currentTarget = null;

            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: hitCount)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    currentTarget = target;
                    return null;
                })
                .BeforeDamage(async () =>
                {
                    hitIndex++;

                    int hitTime = hitIndex switch
                    {
                        1 => 100,
                        2 when hasBurn => 200,
                        2 => 400,
                        3 => 400,
                        _ => 400
                    };

                    await WaitUntil(timer, hitTime);

                    SfxCmd.Play(
                        "res://Kyo/sfx/fire_hit1.ogg",
                        0.7f);

                    if (currentTarget != null)
                    {
                        kyo.PlayVfxOnTarget(
                            currentTarget,
                            "res://Kyo/scenes/vfx.tscn",
                            "bodega_a");
                    }
                })
                .Execute(choiceContext);

            // ANIMATION ENDS AT 750MS
            await WaitUntil(timer, 750);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: hitCount)
                .Execute(choiceContext);
        }

        // EXTRA COMBO HIT FROM THE BURN BONUS
        if (hasBurn && relic != null)
        {
            await relic.GainComboAsync(1);
        }
    }

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}