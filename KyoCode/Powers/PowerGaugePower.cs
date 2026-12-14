using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Kyo.KyoCode.Powers;

public sealed class PowerGaugePower : KyoPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /*
     * ==================================================================
     * >>> KYO PORT — STAT BONUSES, TO BE CHANGED LATER <<<
     * Everything in this region was copied from Tifa's ChiPower.
     * Kyo's bonuses are not defined yet; replace or delete this block.
     * ==================================================================
     */
    #region KYO_PORT_STAT_BONUSES

    private int StrengthBonus
    {
        get
        {
            int bonus = 0;

            if (base.Amount >= 3)
                bonus += 1;

            if (base.Amount >= 6)
                bonus += 1;

            if (base.Amount >= 8)
                bonus += 1;

            if (base.Amount >= 9)
                bonus += base.Amount - 8;

            return bonus;
        }
    }

    private int DexterityBonus
    {
        get
        {
            int bonus = 0;

            if (base.Amount >= 4)
                bonus += 1;

            if (base.Amount >= 6)
                bonus += 1;

            if (base.Amount >= 8)
                bonus += 1;

            if (base.Amount >= 9)
                bonus += base.Amount - 8;

            return bonus;
        }
    }

    private int DrawBonus => base.Amount >= 5 ? 1 : 0;

    private int EnergyBonus => base.Amount >= 7 ? 1 : 0;

    #endregion
    /* ================== END KYO PORT — STAT BONUSES ================== */
}
