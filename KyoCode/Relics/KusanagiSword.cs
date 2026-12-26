using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

namespace Kyo.KyoCode.Relics;

public class KusanagiSword : KyoRelicBase
{
    protected override int StartingPowerGauge => 5;
    public override RelicRarity Rarity => RelicRarity.Ancient;
}