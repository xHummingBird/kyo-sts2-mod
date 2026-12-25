using BaseLib.Hooks;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Powers;

public class ZoningKnowledgePower :
    KyoPower,
    IAfterSpendResource<PowerGauge>
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public async Task AfterSpendResource(
        ICombatState combatState,
        PowerGauge resource,
        AbstractModel? spender,
        int amount)
    {
        if (resource.Owner != Owner.Player)
            return;

        if (amount <= 0)
            return;

        int block = Amount * amount;

        if (block <= 0)
            return;

        Flash();

        await CreatureCmd.GainBlock(
            Owner,
            block,
            ValueProp.Unpowered,
            null,
            false);
    }
}