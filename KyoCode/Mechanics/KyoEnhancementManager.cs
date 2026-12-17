using MegaCrit.Sts2.Core.Entities.Cards;
using Kyo.KyoCode.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Mechanics;

public static class KyoEnhancementManager
{
    public static bool IsEnhanced(CardModel card)
    {
        var creature = card.Owner?.Creature;

        if (creature == null)
            return false;

        if (card is IFollowUp &&
            creature.HasPower<ComboStarterPower>())
            return true;

        if (card is IFinisher &&
            (creature.HasPower<ComboStarterPower>() ||
             creature.HasPower<ComboFollowUpPower>()))
            return true;

        return false;
    }
}