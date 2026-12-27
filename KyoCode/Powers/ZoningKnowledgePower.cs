using BaseLib.Hooks;
using Godot;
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
        GD.Print(
            $"[ZoningKnowledge] Hook called. " +
            $"Amount: {amount}, " +
            $"Owner matches: {resource.Owner == Owner.Player}");

        if (resource.Owner != Owner.Player || amount <= 0)
            return;

        int block = Amount * amount;

        GD.Print(
            $"[ZoningKnowledge] Granting {block} Block");

        Flash();

        await CreatureCmd.GainBlock(
            Owner,
            block,
            ValueProp.Unpowered,
            null,
            false);
    }
}