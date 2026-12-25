using System;
using MegaCrit.Sts2.Core.Commands;

namespace Kyo.KyoCode.Extensions;

public static class AudioHelper
{
    private static readonly Random rng = new Random();

    private const float VoiceVolume = 0.7f;

    // =============================================================
    // VOICE CONFIGURATION
    // =============================================================

    private static bool VoiceEnabled =>
        KyoConfig.EnableVoice;

    private static string GetVoicePath(string fileName)
    {
        return $"res://Kyo/sounds/{fileName}";
    }

    // =============================================================
    // VOICE POOLS
    // =============================================================

    private static readonly string[] attackSfx =
    {
        "attack_1.ogg",
        "attack_2.ogg",
        "attack_3.ogg",
        "attack_4.ogg",
        "attack_5.ogg",
        "attack_6.ogg",
        "attack_7.ogg",
        "attack_8.ogg"
        
    };

    private static readonly string[] phraseSfx =
    {
        "phrase_1.ogg",
        "phrase_2.ogg",
        "phrase_3.ogg",
        "phrase_4.ogg",
        "phrase_5.ogg",
    };

    private static readonly string[] damagedSfx =
    {
        "hit_low_1.ogg",
        "hit_low_2.ogg",
    };

    private static readonly string[] highDamagedSfx =
    {
        "hit_high_1.ogg",
        "hit_high_2.ogg",
    };

    private static readonly string[] criticalDamagedSfx =
    {
        "hit_critical_1.ogg",
        "hit_critical_2.ogg",
    };

    private static readonly string[] victorySfx =
    {
        "victory_1.ogg",
        "victory_2.ogg",
    };

    private static readonly string[] bodyGa1Sfx =
    {
        "bodyga_1.ogg",
        "bodyga_2.ogg",
    };

    private static readonly string[] bodyGa2Sfx =
    {
        "bodyga2_1.ogg",
        "bodyga2_2.ogg",
        "bodyga2_3.ogg",
    };

    private static readonly string[] moeroSfx =
    {
        "moero_1.ogg",
        "moero_2.ogg",
    };

    private static readonly string[] gameoverSfx =
    {
        "gameover (1).wav",
        "gameover (2).wav"
    };

    // =============================================================
    // DIRECT VOICE PLAYBACK
    // =============================================================

    public static void PlayVoice(string fileName)
    {
        if (!VoiceEnabled)
            return;

        if (string.IsNullOrWhiteSpace(fileName))
            return;

        SfxCmd.Play(
            GetVoicePath(fileName),
            VoiceVolume);
    }

    // =============================================================
    // RANDOM VOICE PLAYBACK
    // =============================================================

    public static void PlayRandom(string[] pool)
    {
        if (!VoiceEnabled)
            return;

        if (pool == null || pool.Length == 0)
            return;

        int index = rng.Next(pool.Length);

        SfxCmd.Play(
            GetVoicePath(pool[index]),
            VoiceVolume);
    }

    // =============================================================
    // ATTACK
    // =============================================================

    public static void PlayRandomAttack()
    {
        PlayRandom(attackSfx);
    }

    // =============================================================
    // PHRASE
    // =============================================================

    public static void PlayRandomPhrase()
    {
        PlayRandom(phraseSfx);
    }

    // =============================================================
    // DAMAGED
    // =============================================================

    public static void PlayRandomDamaged()
    {
        PlayRandom(damagedSfx);
    }

    // =============================================================
    // HIGH DAMAGE
    // =============================================================

    public static void PlayRandomDamagedHigh()
    {
        PlayRandom(highDamagedSfx);
    }

    // =============================================================
    // CRITICAL DAMAGE
    // =============================================================

    public static void PlayRandomDamagedCritical()
    {
        PlayRandom(criticalDamagedSfx);
    }

    // =============================================================
    // VICTORY
    // =============================================================

    public static void PlayRandomVictory()
    {
        PlayRandom(victorySfx);
    }

    // =============================================================
    // GAME OVER
    // =============================================================

    public static void PlayRandomGameover()
    {
        PlayRandom(gameoverSfx);
    }
    
    public static void PlayRandomBodyGa1()
    {
        PlayRandom(bodyGa1Sfx);
    }
    
    public static void PlayRandomBodyGa2()
    {
        PlayRandom(bodyGa2Sfx);
    }
    
    public static void PlayRandomMoero()
    {
        PlayRandom(moeroSfx);
    }
}