using System.Reflection;
using BaseLib.Config;
using Godot;
using HarmonyLib;
using Kyo.KyoCode.Extensions;
using MegaCrit.Sts2.Core.Modding;

namespace Kyo.KyoCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Kyo"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);
    
    public static void Initialize()
    {
        Harmony harmony = new(ModId);
        var assembly = Assembly.GetExecutingAssembly();
        Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);
        harmony.PatchAll(assembly);
        
        ModConfigRegistry.Register(
            ModId,
            new KyoConfig());
    }
}