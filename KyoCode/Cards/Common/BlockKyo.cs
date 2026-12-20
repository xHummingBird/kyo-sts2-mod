using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Kyo.KyoCode.Cards;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Cards.Common;

public class BlockKyo : KyoCard
{
    public BlockKyo() : base(
        0,
        CardType.Skill,
        CardRarity.Common,
        TargetType.Self)
    {
        CustomResources<PowerGauge>.SetCanonicalCost(this, 1);
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(10m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
    }
}
