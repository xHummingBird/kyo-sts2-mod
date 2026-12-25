using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Powers;

public class ChainReactionPower : KyoPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurnPower>()
    ];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (amount <= 0 ||
            applier != Owner ||
            power is not BurnPower)
        {
            return;
        }

        Flash();

        foreach (var enemy in CombatState
                     .GetOpponentsOf(Owner)
                     .Where(enemy => enemy.IsHittable)
                     .ToList())
        {
            await CreatureCmd.Damage(
                choiceContext,
                enemy,
                Amount,
                ValueProp.Unpowered,
                Owner);
        }
    }
}