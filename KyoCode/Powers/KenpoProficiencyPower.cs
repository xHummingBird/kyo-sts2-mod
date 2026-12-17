using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Powers;

public class KenpoProficiencyPower : KyoPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool TryModifyKeywordsInCombat(
        CardModel card,
        ISet<CardKeyword> keywords)
    {
        if (card.Owner != Owner.Player)
            return false;

        if (card is not IFinisher)
            return false;

        return keywords.Add(CardKeyword.Retain);
    }
}