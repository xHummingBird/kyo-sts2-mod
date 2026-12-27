using System.Linq;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Cards.Uncommon;

public class Backstep() : KyoCard(
    0,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self
)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(4m, ValueProp.Move)
    ];
    
    protected override bool ShouldGlowGoldInternal => HasPlayedFinisherOrFollowUpThisTurn;

    private bool HasPlayedFinisherOrFollowUpThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                (entry.CardPlay.Card is IFinisher || entry.CardPlay.Card is IFollowUp));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool hadComboCard = HasPlayedFinisherOrFollowUpThisTurn;

        await CommonActions.CardBlock(this, cardPlay);

        if (hadComboCard)
        {
            await PowerCmd.Apply<BlockNextTurnPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars.Block.BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
    }
}
