using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Kyo.KyoCode.Extensions;

public static class KyoAssets
{
    private static PackedScene? _kyoScene;
    private static PackedScene? _vfxScene;

    private const string KyoScenePath = "res://Kyo/scenes/kyo.tscn";
    private const string VfxPath = "res://Kyo/scenes/vfx.tscn";
    
    public static bool IsKyoInRun(IRunState runState)
    {
        return runState?.Players?.Any(
            p => p?.Character is Kyo.KyoCode.Character.Kyo
        ) ?? false;
    }

    public static PackedScene? KyoScene
    {
        get
        {
            _kyoScene = LoadOrReload(_kyoScene, KyoScenePath, "Kyo scene");
            return _kyoScene;
        }
    }

    public static PackedScene? IceScene
    {
        get
        {
            _vfxScene = LoadOrReload(_vfxScene, VfxPath, "Ice VFX");
            return _vfxScene;
        }
    }

    private static PackedScene? LoadOrReload(PackedScene? cachedScene, string path, string label)
    {
        if (cachedScene != null && GodotObject.IsInstanceValid(cachedScene))
            return cachedScene;

        GD.Print($"KyoAssets: Loading {label} from {path}");

        var scene = GD.Load<PackedScene>(path);

        if (scene == null)
        {
            GD.PrintErr($"KyoAssets: FAILED to load {label}: {path}");
            return null;
        }

        GD.Print($"KyoAssets: Loaded {label}");
        return scene;
    }

    public static void EnsurePreloaded()
    {
        _ = KyoScene;
        _ = IceScene;
        
        GD.Print("KyoAssets: EnsurePreloaded finished");
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterActEntered))]
public static class KyoAfterActEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Kyo)
        //     return;
        if (!KyoAssets.IsKyoInRun(runState))
            return;
        
        GD.Print("AfterActEntered: Kyo detected → preloading");

        KyoAssets.EnsurePreloaded();
    }
}


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
public static class KyoAfterRoomEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState, AbstractRoom room)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Kyo)
        //     return;
        if (!KyoAssets.IsKyoInRun(runState))
            return;
        
        GD.Print($"AfterRoomEntered: Kyo detected → preloading. Room = {room.GetType().Name}");

        KyoAssets.EnsurePreloaded();
    }
}
