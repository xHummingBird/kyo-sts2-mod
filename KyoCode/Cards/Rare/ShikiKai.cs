using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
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

namespace Kyo.KyoCode.Cards.Rare;

public class ShikiKai() : KyoCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy),
    IFollowUp
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new HitCountVar(2)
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

    private bool IsFree =>
        Owner.Creature.HasPower<ComboStarterPower>() ||
        Relic?.StoredCombo >= 20;

    protected override bool ShouldGlowGoldInternal =>
        IsFree;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Relic;
        var creature = Owner.Creature;

        // BODY GA
        if (relic != null && relic.BodyGa == 1)
        {
            AudioHelper.PlayRandomBodyGa2();
            relic.BodyGa = 0;
        }
        else AudioHelper.PlayRandomPhrase();

        // FALLBACK
        if (Owner.Character is not Character.Kyo kyo)
        {
            await CommonActions.CardAttack(
                    this,
                    play,
                    hitCount: DynamicVars["HitCount"].IntValue)
                .Execute(choiceContext);

            return;
        }

        // START TIMELINE BEFORE DASH
        var timer = Stopwatch.StartNew();

        // DASH IF NEEDED
        bool dashed = await kyo.KyoDashTo(
            creature,
            play.Target,
            durationSeconds: 0.2f,
            distance: 200f,
            forceMove: false,
            forceLeftSide: true,
            overrideAnim: "shikikai");

        // PLAY ANIMATION IF DASH WAS SKIPPED
        if (!dashed)
        {
            kyo.PlayAnimation(
                creature,
                "shikikai");
        }

        int hitIndex = 0;
        Creature? currentTarget = null;

        await CommonActions.CardAttack(
                this,
                play,
                hitCount: DynamicVars["HitCount"].IntValue)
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

                await WaitUntil(
                    timer,
                    hitIndex == 1 ? 67 : 267);

                SfxCmd.Play("res://Kyo/sounds/kick.ogg", 0.7f);

                if (currentTarget != null)
                {
                    kyo.PlayVfxOnTarget(
                        currentTarget,
                        "res://Kyo/scenes/vfx.tscn",
                        "hit");
                }
            })
            .Execute(choiceContext);

        await WaitUntil(timer, 450);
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