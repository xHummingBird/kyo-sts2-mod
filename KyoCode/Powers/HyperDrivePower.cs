using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Hooks;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Powers;

public sealed class HyperDrivePower :
    KyoPower,
    IModifyResourceCostInCombat<PowerGauge>
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    // ENERGY COST
    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner.Creature != Owner ||
            card.Type != CardType.Attack)
        {
            return false;
        }

        modifiedCost = 0m;
        return true;
    }

    // POWER GAUGE COST
    public decimal ModifyResourceCostInCombat(
        CardModel card,
        PowerGauge resource,
        decimal originalCost)
    {
        if (card.Owner.Creature != Owner ||
            card.Type != CardType.Attack)
        {
            return originalCost;
        }

        return 0m;
    }

    // END OF TURN
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return;

        PowerGaugeManager.Reset(Owner.Player!);

        await PowerCmd.Remove(this);
    }
}