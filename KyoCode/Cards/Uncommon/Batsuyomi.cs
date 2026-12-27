using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Kyo.KyoCode.Extensions;
using Kyo.KyoCode.Mechanics;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Cards.Uncommon;

public class Batsuyomi : KyoCard, IFinisher
{
    public Batsuyomi() : base(
        0,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 3);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move),
        new PowerVar<BurnPower>(2)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        KyoEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KyoStaticHoverTips.ComboFinisher,
        HoverTipFactory.FromPower<BurnPower>()
    ];

    private KyoRelicBase? Relic =>
        Owner.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;
        var relic = Relic;

        // COUNT ATTACKS PLAYED THIS TURN
        int attacksPlayed =
            CombatManager.Instance.History.CardPlaysFinished.Count(
                entry =>
                    entry.HappenedThisTurn(CombatState) &&
                    entry.CardPlay.Card.Owner == Owner &&
                    entry.CardPlay.Card.Type == CardType.Attack);
        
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

            // BATSUYOMI ANIMATION
            kyo.PlayAnimation(
                creature,
                "batsuyomi");

            // BODY GA
            if (relic != null && relic.BodyGa == 1)
            {
                AudioHelper.PlayRandomBodyGa2();
                relic.BodyGa = 0;
            }
            else AudioHelper.PlayRandomPhrase();

            // HIT AT 133MS
            await Task.Delay(133);

            SfxCmd.Play(
                "res://Kyo/sfx/fire_hit1.ogg",
                0.6f);

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "hit");

            kyo.PlayVfxOnTarget(
                play.Target,
                "res://Kyo/scenes/vfx.tscn",
                "bodega_b");

            await CommonActions.CardAttack(
                    this,
                    play)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .Execute(choiceContext);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play)
                .Execute(choiceContext);
        }

        // APPLY BURN
        if (play.Target != null &&
            play.Target.IsAlive &&
            attacksPlayed > 0)
        {
            int burnAmount =
                DynamicVars["BurnPower"].IntValue *
                attacksPlayed;

            await PowerCmd.Apply<BurnPower>(
                choiceContext,
                play.Target,
                burnAmount,
                creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["BurnPower"].UpgradeValueBy(1);
    }
}