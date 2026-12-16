using BaseLib.Abstracts;

namespace Kyo.KyoCode.Mechanics;

/// <summary>
/// Kyo's Power Gauge resource type.
/// Maximum intended gauge: 10. Starting gauge: 0 (the starter relic grants 1).
/// Every 10 Combo accumulated awards 1 gauge through KyoRelicBase.
///
/// This is the BaseLib resource declaration only. Resource registration,
/// amount management, spending, and display must be connected to the
/// installed BaseLib version's CustomResource API.
/// </summary>
public class PowerGauge : CustomResource
{
    public const int Maximum = 10;
    public const int InitialAmount = 0;

    public static int ClampAmount(int amount)
    {
        return Math.Clamp(amount, 0, Maximum);
    }

    public static int EffectiveCost(int baseCost, bool validSequence)
    {
        return Math.Max(0, baseCost - (validSequence ? 1 : 0));
    }
}
