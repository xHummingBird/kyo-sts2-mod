using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using Kyo.KyoCode.Mechanics;

namespace Kyo.KyoCode.Powers;

public sealed class PowerGaugeNextTurnPower : KyoPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        await PowerGaugeManager.GainPowerGaugeAsync(player, Amount);
        await PowerCmd.Remove(this);
    }
}