using System.Linq;
using System.Threading.Tasks;
using BaseLib.Hooks;
using Kyo.KyoCode.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Powers;

public class FistOfTheKusanagiPower :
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

        await TriggerDamage();
    }

    public async Task OnPowerGaugeGained()
    {
        await TriggerDamage();
    }

    private async Task TriggerDamage()
    {
        var enemies = CombatState
            .GetOpponentsOf(Owner)
            .Where(enemy => enemy.IsHittable)
            .ToList();

        if (enemies.Count == 0)
            return;

        Flash();

        foreach (var enemy in enemies)
        {
            await CreatureCmd.Damage(
                new ThrowingPlayerChoiceContext(),
                enemy,
                Amount,
                ValueProp.Unpowered,
                null,
                null);
        }
    }
}