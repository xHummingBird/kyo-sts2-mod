using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace Kyo.KyoCode.Relics;

public sealed class SchoolUniform : KyoRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart()
    {
        var comboRelic = Owner.GetRelic<KyoRelicBase>();

        if (comboRelic == null)
            return Task.CompletedTask;

        Flash();

        comboRelic.GainCombo(10);

        return Task.CompletedTask;
    }
}