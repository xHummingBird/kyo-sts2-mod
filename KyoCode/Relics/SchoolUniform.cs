using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace Kyo.KyoCode.Relics;

public sealed class SchoolUniform : KyoRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) ||
            Owner.PlayerCombatState.TurnNumber != 1)
        {
            return Task.CompletedTask;
        }

        var comboRelic = Owner.GetRelic<KyoRelicBase>();

        if (comboRelic == null)
            return Task.CompletedTask;

        Flash();

        comboRelic.GainCombo(10);

        return Task.CompletedTask;
    }
}