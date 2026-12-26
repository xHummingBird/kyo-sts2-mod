using System;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace Kyo.KyoCode.Extensions;

public static class BattleTheme
{
    // ============================================================
    // CONFIGURATION
    // ============================================================

    private const string MusicBus = "bus:/master/music";

    private const float MusicVolume = 0f;
    private const float FanfareVolume = 0f;
    private const float GameOverVolume = 0f;

    // ============================================================
    // MUSIC TRACK
    // ============================================================

    private sealed record MusicTrack(
        string Path,
        float VolumeDb = 0f
    );

    // ============================================================
    // STATE
    // ============================================================

    private static bool _vanillaMusicMuted;
    private static float _savedMusicBusVolume = 1f;

    private static AudioStreamPlayer? _battlePlayer;
    private static AudioStreamPlayer? _fanfarePlayer;
    private static AudioStreamPlayer? _gameOverPlayer;

    private static float _currentBattleVolumeDb = MusicVolume;
    private static float _currentFanfareVolumeDb = FanfareVolume;
    private static float _currentGameOverVolumeDb = GameOverVolume;

    public static bool IsBattleThemeActive =>
        _vanillaMusicMuted;

    // ============================================================
    // VICTORY / GAME OVER
    // ============================================================

    private static readonly MusicTrack VictoryFanfare =
        new(
            "res://Kyo/music/1-13. Winner.mp3",
            -8f
        );

    private static readonly MusicTrack VictoryFanfareShort =
        new(
            "res://Kyo/music/1-13. Winner.mp3",
            -8f
        );

    private static readonly MusicTrack GameOverTheme =
        new(
            "res://Kyo/music/1-22. Loser.mp3",
            -8f
        );

    // ============================================================
    // NORMAL
    // ============================================================

    private static readonly MusicTrack[] Act1Normal =
    [
        new(
            "res://Kyo/music/1-09. Esaka Continues... (Japan Team).mp3",
            -8f
        )
    ];

    private static readonly MusicTrack[] Act2Normal =
    [
        new(
            "res://Kyo/music/1-09. Esaka Continues... (Japan Team).mp3",
            -8f
        ),
        new(
            "res://Kyo/music/03 esaka (Heroes Team Theme).mp3",
            -5f
        )
    ];

    private static readonly MusicTrack[] Act3Normal =
    [
        new(
            "res://Kyo/music/1-09. Esaka Continues... (Japan Team).mp3",
            -8f
        ),
        new(
            "res://Kyo/music/03 esaka (Heroes Team Theme).mp3",
            -5f
        ),
        new(
            "res://Kyo/music/1-20. Good Bye Esaka -Arranged Version- (N.E.S.T.S Kyo Kusanagi).mp3",
            -8f
        )
    ];

    // ============================================================
    // ELITE
    // ============================================================

    private static readonly MusicTrack[] Act1Elite =
    [
        new("res://Kyo/music/06. Tears (99 Kyo).mp3", 0f)
    ];

    private static readonly MusicTrack[] Act2Elite =
    [
        new("res://Kyo/music/06. Tears (99 Kyo).mp3", 0f),
        new("res://Kyo/music/04 FUNKY ESAKA (Japan Stage).mp3", -5f),
    ];

    private static readonly MusicTrack[] Act3Elite =
    [
        new("res://Kyo/music/1-04. Yappari ESAKA (JAPAN TEAM BGM).mp3", -9f),
        new("res://Kyo/music/04 FUNKY ESAKA (Japan Stage).mp3", -5f)
    ];

    // ============================================================
    // BOSS
    // ============================================================

    private static readonly MusicTrack[] Act1Boss =
    [
        new("res://Kyo/music/1-04. Yappari ESAKA (JAPAN TEAM BGM).mp3", -9f),
    ];

    private static readonly MusicTrack[] Act2Boss =
    [
        new("res://Kyo/music/3-03. Esaka -KOF XI- (Japan Team).mp3", -7f),
    ];

    private static readonly MusicTrack[] Act3Boss =
    [
        new("res://Kyo/music/2-20. New Order -KOF XIV ver.- (Fateful Battle BGM7).mp3", -9f),
    ];

    // ============================================================
    // VANILLA MUSIC CONTROL
    // ============================================================

    public static void StopVanillaMusicOnly()
    {
        if (_vanillaMusicMuted)
            return;

        var controller = NRunMusicController.Instance;

        if (controller == null)
            return;

        var proxyField = AccessTools.Field(
            typeof(NRunMusicController),
            "_proxy");

        if (proxyField == null)
            return;

        var proxy =
            proxyField.GetValue(controller) as Node;

        if (proxy == null)
            return;

        proxy.Call("stop_music");

        _vanillaMusicMuted = true;
    }

    public static void ResumeVanillaMusic()
    {
        if (!_vanillaMusicMuted)
            return;

        var controller = NRunMusicController.Instance;

        if (controller == null)
            return;

        var proxyField = AccessTools.Field(
            typeof(NRunMusicController),
            "_proxy");

        var currentTrackField = AccessTools.Field(
            typeof(NRunMusicController),
            "_currentTrack");

        if (proxyField == null ||
            currentTrackField == null)
            return;

        var proxy =
            proxyField.GetValue(controller) as Node;

        string? currentTrack =
            currentTrackField.GetValue(controller) as string;

        if (proxy == null)
            return;

        _vanillaMusicMuted = false;

        if (string.IsNullOrEmpty(currentTrack))
            return;

        proxy.Call(
            "update_music",
            currentTrack);

        proxy.Call(
            "update_global_parameter",
            "Progress",
            7);
    }

    public static void RestoreVanillaMusic()
    {
        if (!_vanillaMusicMuted)
            return;

        if (FmodAudio.BusExists(MusicBus))
        {
            float currentBgmVolume =
                SaveManager.Instance?
                    .SettingsSave?
                    .VolumeBgm
                ?? _savedMusicBusVolume;

            FmodAudio.SetBusVolume(
                MusicBus,
                currentBgmVolume);

            GD.Print(
                $"Restored STS2 music bus to " +
                $"{currentBgmVolume}");
        }

        _vanillaMusicMuted = false;
    }

    // ============================================================
    // VOLUME
    // ============================================================

    private static float ScaleDbByBgmSetting(
        float baseVolumeDb)
    {
        float bgmSetting =
            SaveManager.Instance?
                .SettingsSave?
                .VolumeBgm
            ?? 1f;

        if (bgmSetting <= 0f)
            return -80f;

        float linearVolume =
            Mathf.DbToLinear(baseVolumeDb);

        linearVolume *= bgmSetting;

        return Mathf.LinearToDb(
            Math.Max(
                linearVolume,
                0.0001f));
    }

    public static void RefreshCustomMusicVolumes()
    {
        SetPlayerVolume(
            _battlePlayer,
            _currentBattleVolumeDb);

        SetPlayerVolume(
            _fanfarePlayer,
            _currentFanfareVolumeDb);

        SetPlayerVolume(
            _gameOverPlayer,
            _currentGameOverVolumeDb);
    }

    private static void SetPlayerVolume(
        AudioStreamPlayer? player,
        float baseVolumeDb)
    {
        if (player == null)
            return;

        if (!GodotObject.IsInstanceValid(player))
            return;

        player.VolumeDb =
            ScaleDbByBgmSetting(
                baseVolumeDb);
    }

    // ============================================================
    // BATTLE MUSIC
    // ============================================================

    public static void Play(
        ulong netId,
        int actIndex,
        RoomType roomType)
    {
        if (!KyoConfig.EnableCustomBattleMusic)
            return;

        if (!IsLocalPlayer(netId))
            return;

        StopBattleMusic();
        StopFanfare();
        StopGameOverMusic();

        RefreshVanillaMusicStop();

        MusicTrack[] pool =
            GetPool(actIndex, roomType);

        if (pool.Length == 0)
        {
            ResumeVanillaMusic();
            return;
        }

        MusicTrack track =
            pool[Random.Shared.Next(pool.Length)];

        AudioStream? stream =
            GD.Load<AudioStream>(track.Path);

        if (stream == null)
        {
            GD.PrintErr(
                $"Failed to load Kyo battle music: " +
                $"{track.Path}");

            ResumeVanillaMusic();
            return;
        }

        if (stream is AudioStreamMP3 mp3)
        {
            mp3.Loop = true;
        }

        _currentBattleVolumeDb =
            MusicVolume + track.VolumeDb;

        var player = new AudioStreamPlayer
        {
            Name = "KyoBattleMusic",

            Stream = stream,

            Bus = "Master",

            VolumeDb =
                ScaleDbByBgmSetting(
                    _currentBattleVolumeDb)
        };

        _battlePlayer = player;

        player.Finished += () =>
        {
            if (ReferenceEquals(
                    _battlePlayer,
                    player))
            {
                _battlePlayer = null;
            }

            if (GodotObject.IsInstanceValid(player))
            {
                player.QueueFree();
            }
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            _battlePlayer = null;
            player.QueueFree();

            ResumeVanillaMusic();
            return;
        }

        parent.AddChild(player);

        player.Play();

        GD.Print(
            $"Playing looping Kyo music: " +
            $"{track.Path} " +
            $"(Volume: {_currentBattleVolumeDb} dB)");
    }

    private static void StopBattleMusic()
    {
        StopPlayer(
            ref _battlePlayer);
    }

    // ============================================================
    // VICTORY FANFARE
    // ============================================================

    public static void PlayVictoryFanfare(
        ulong netId,
        bool isBoss)
    {
        if (!KyoConfig.EnableCustomVictoryMusic)
            return;

        if (!IsLocalPlayer(netId))
            return;

        StopBattleMusic();
        StopFanfare();
        StopGameOverMusic();

        StopVanillaMusicOnly();

        MusicTrack track =
            isBoss
                ? VictoryFanfare
                : VictoryFanfareShort;

        AudioStream? stream =
            GD.Load<AudioStream>(track.Path);

        if (stream == null)
        {
            ResumeVanillaMusic();
            return;
        }

        _currentFanfareVolumeDb =
            FanfareVolume + track.VolumeDb;

        var player = new AudioStreamPlayer
        {
            Name = "KyoVictoryFanfare",

            Stream = stream,

            Bus = "Master",

            VolumeDb =
                ScaleDbByBgmSetting(
                    _currentFanfareVolumeDb)
        };

        _fanfarePlayer = player;

        player.Finished += () =>
        {
            if (ReferenceEquals(
                    _fanfarePlayer,
                    player))
            {
                _fanfarePlayer = null;
            }

            if (GodotObject.IsInstanceValid(player))
            {
                player.QueueFree();
            }
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            _fanfarePlayer = null;
            player.QueueFree();
            return;
        }

        parent.AddChild(player);

        player.Play();

        GD.Print(
            $"Playing Kyo victory fanfare: " +
            $"{track.Path} " +
            $"(Volume: {_currentFanfareVolumeDb} dB)");
    }

    private static void StopFanfare()
    {
        StopPlayer(
            ref _fanfarePlayer);
    }

    // ============================================================
    // GAME OVER
    // ============================================================

    public static void PlayGameOverTheme()
    {
        if (!KyoConfig.EnableCustomGameOverMusic)
            return;

        StopBattleMusic();
        StopFanfare();
        StopGameOverMusic();

        StopVanillaMusicOnly();

        MusicTrack track =
            GameOverTheme;

        AudioStream? stream =
            GD.Load<AudioStream>(track.Path);

        if (stream == null)
        {
            ResumeVanillaMusic();
            return;
        }

        _currentGameOverVolumeDb =
            GameOverVolume + track.VolumeDb;

        var player = new AudioStreamPlayer
        {
            Name = "KyoGameOverMusic",

            Stream = stream,

            Bus = "Master",

            VolumeDb =
                ScaleDbByBgmSetting(
                    _currentGameOverVolumeDb)
        };

        _gameOverPlayer = player;

        player.Finished += () =>
        {
            if (ReferenceEquals(
                    _gameOverPlayer,
                    player))
            {
                _gameOverPlayer = null;
            }

            if (GodotObject.IsInstanceValid(player))
            {
                player.QueueFree();
            }
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            _gameOverPlayer = null;
            player.QueueFree();
            return;
        }

        parent.AddChild(player);

        player.Play();

        GD.Print(
            $"Playing Kyo game over theme: " +
            $"{track.Path} " +
            $"(Volume: {_currentGameOverVolumeDb} dB)");
    }

    private static void StopGameOverMusic()
    {
        StopPlayer(
            ref _gameOverPlayer);
    }

    // ============================================================
    // CLEANUP
    // ============================================================

    public static void Stop()
    {
        StopBattleMusic();
        StopFanfare();
        StopGameOverMusic();

        ResumeVanillaMusic();

        GD.Print(
            "Stopped all Kyo music");
    }

    private static void StopPlayer(
        ref AudioStreamPlayer? playerField)
    {
        AudioStreamPlayer? player =
            playerField;

        playerField = null;

        if (player == null)
            return;

        if (!GodotObject.IsInstanceValid(player))
            return;

        player.Stop();
        player.QueueFree();
    }

    // ============================================================
    // POOL SELECTION
    // ============================================================

    private static MusicTrack[] GetPool(
        int actIndex,
        RoomType roomType)
    {
        if (roomType == RoomType.Boss)
        {
            return actIndex switch
            {
                1 => Act1Boss,
                2 => Act2Boss,
                _ => Act3Boss
            };
        }

        if (roomType == RoomType.Elite)
        {
            return actIndex switch
            {
                1 => Act1Elite,
                2 => Act2Elite,
                _ => Act3Elite
            };
        }

        return actIndex switch
        {
            1 => Act1Normal,
            2 => Act2Normal,
            _ => Act3Normal
        };
    }

    private static bool IsLocalPlayer(
        ulong netId)
    {
        return RunManager.Instance != null
            && RunManager.Instance.NetService != null
            && netId ==
                RunManager.Instance.NetService.NetId;
    }
    
    public static void RefreshVanillaMusicStop()
    {
        var controller = NRunMusicController.Instance;

        if (controller == null)
            return;

        var proxyField = AccessTools.Field(
            typeof(NRunMusicController),
            "_proxy");

        if (proxyField == null)
            return;

        var proxy =
            proxyField.GetValue(controller) as Node;

        if (proxy == null)
            return;

        proxy.Call("stop_music");

        _vanillaMusicMuted = true;
    }
}

// ================================================================
// PROCEED CLEANUP
// ================================================================

[HarmonyPatch(
    typeof(NProceedButton),
    "OnRelease")]
public static class StopKyoMusicOnProceedPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        BattleTheme.Stop();
    }
}

// ================================================================
// MAIN MENU RESTORE
// ================================================================

[HarmonyPatch(
    typeof(NMainMenu),
    "_Ready")]
public static class RestoreKyoMusicOnMainMenuPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        BattleTheme.Stop();
    }
}

// ================================================================
// BGM SLIDER SYNC
// ================================================================

[HarmonyPatch(
    typeof(NAudioManager),
    nameof(NAudioManager.SetBgmVol))]
public static class KyoBgmVolumePatch
{
    [HarmonyPostfix]
    public static void Postfix(float __0)
    {
        BattleTheme.RefreshCustomMusicVolumes();
    }
}