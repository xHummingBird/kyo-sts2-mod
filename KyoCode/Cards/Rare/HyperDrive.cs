using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Powers;

namespace Kyo.KyoCode.Cards.Rare;

public class HyperDrive() : KyoCard(
    3,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self
)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HyperDrivePower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
