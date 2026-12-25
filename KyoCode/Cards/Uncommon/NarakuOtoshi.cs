using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class NarakuOtoshi() : KyoCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.Combo
    ];

    private KyoRelicBase? Relic =>
        Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

    private bool HasPlayedCombo =>
        Owner.Relics
            .OfType<KyoRelicBase>()
            .Any(relic => relic.HasComboPlayedThisTurn);

    protected override bool ShouldGlowGoldInternal =>
        HasPlayedCombo;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        if (Owner.Character is Character.Kyo kyo &&
            play.Target != null)
        {
            await kyo.KyoDashTo(
                creature,
                play.Target);

            kyo.PlayAnimation(
                creature,
                "naraku_otoshi",
                forceRestart: true);

            var relic = Relic;

            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else AudioHelper.PlayRandomPhrase();

            await Task.Delay(150);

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

            // Finish at 400ms from animation start.
            await Task.Delay(250);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
    
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this && HasPlayedCombo)
        {
            EnergyCost.SetThisTurn(0);
        }

        return Task.CompletedTask;
    }
}