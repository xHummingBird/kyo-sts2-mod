using BaseLib.Config;

namespace Kyo.KyoCode.Extensions;

public sealed class KyoConfig : SimpleModConfig
{
    [ConfigSection("Audio")]
    public static bool EnableCustomBattleMusic { get; set; } = true;

    public static bool EnableCustomVictoryMusic { get; set; } = true;
    
    public static bool EnableCustomGameOverMusic { get; set; } = true;

    public static bool EnableVoice { get; set; } = true;
}