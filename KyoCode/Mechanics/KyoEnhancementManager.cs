using MegaCrit.Sts2.Core.Entities.Cards;
using Kyo.KyoCode.Powers;
using Kyo.KyoCode.Relics;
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
    
    public static bool MeetsComboRequirement(
        CardModel card,
        int requiredCombo)
    {
        var creature = card.Owner?.Creature;

        if (creature == null)
            return false;

        if (creature.HasPower<ComboStarterPower>())
            return true;

        var relic = card.Owner?.Relics
            .OfType<KyoRelicBase>()
            .FirstOrDefault();

        return relic?.StoredCombo >= requiredCombo;
    }
}