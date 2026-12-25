using BaseLib.Hooks;
using Kyo.KyoCode.Cards.Rare;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Powers;

public class ComboStarterPower : KyoPower, IModifyResourceCostInCombat<PowerGauge>
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public decimal ModifyResourceCostInCombat(
        CardModel card,
        PowerGauge resource,
        decimal originalCost)
    {
        if (card.Owner?.Creature != Owner)
            return originalCost;

        if (card is not IFinisher)
            return originalCost;

        if (Owner.HasPower<ComboFollowUpPower>())
            return originalCost;

        return Math.Max(0m, originalCost - 1m);
    }
    
    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner.Creature != Owner ||
            card is not ShikiKai ||
            (card.Pile?.Type != PileType.Hand &&
             card.Pile?.Type != PileType.Play))
        {
            return false;
        }

        modifiedCost = 0;
        return true;
    }
}