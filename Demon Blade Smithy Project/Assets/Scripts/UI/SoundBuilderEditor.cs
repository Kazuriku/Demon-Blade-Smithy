#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

public class SoundBuilderEditor : Editor
{
    private const string AudioRoot = "Assets/Audio";
    private const string BgmFolder = "Assets/Audio/BGM";
    private const string JapaneseBgmFolder = "Assets/Audio/BGM/Japanese_Bgm";
    private const string SfxFolder = "Assets/Audio/SFX";
    private const int SampleRate = 44100;

    [MenuItem("YodoSmithy/Setup Sound System (BGM & SFX)")]
    public static void SetupSoundSystem()
    {
        if (!AssetDatabase.IsValidFolder(AudioRoot)) AssetDatabase.CreateFolder("Assets", "Audio");
        if (!AssetDatabase.IsValidFolder(BgmFolder)) AssetDatabase.CreateFolder(AudioRoot, "BGM");
        if (!AssetDatabase.IsValidFolder(SfxFolder)) AssetDatabase.CreateFolder(AudioRoot, "SFX");

        // 1. Ensure SFX Wav Files exist
        string slashSfxPath = $"{SfxFolder}/SFX_SwordSlash.wav";
        string hammerSfxPath = $"{SfxFolder}/SFX_ForgeHammer.wav";
        string clickSfxPath = $"{SfxFolder}/SFX_UIClick.wav";

        if (!File.Exists(slashSfxPath)) WriteWav(slashSfxPath, GenerateSwordSlashSFX(0.28f));
        if (!File.Exists(hammerSfxPath)) WriteWav(hammerSfxPath, GenerateForgeHammerSFX(0.55f));
        if (!File.Exists(clickSfxPath)) WriteWav(clickSfxPath, GenerateUIClickSFX(0.08f));

        AssetDatabase.Refresh();

        // 2. Attach SoundManager to Managers GameObject and wire Japanese_Bgm tracks
        GameObject managers = GameObject.Find("Managers");
        if (managers == null) managers = new GameObject("Managers");

        SoundManager sm = managers.GetComponent<SoundManager>();
        if (sm == null) sm = managers.AddComponent<SoundManager>();

        sm.EnsureAudioSources();

        sm.titleBGM = LoadBgmClip("Dream Sakura_Loop.ogg", "Dream Sakura-remix.mp3");
        sm.storyBGM = LoadBgmClip("Mysterious Kyoto.mp3", "Mysterious Kyoto.mp3");
        sm.combatBGM = LoadBgmClip("Mountain God's Shrine_Loop.ogg", "Mountain God's Shrine.mp3");
        sm.bossBGM = LoadBgmClip("Shamisen Samurai Rock_Loop.ogg", "Shamisen Samurai Rock.mp3");
        sm.endingBGM = LoadBgmClip("Voice of Evening Calm.mp3", "Voice of Evening Calm.mp3");

        sm.swordSlashSFX = AssetDatabase.LoadAssetAtPath<AudioClip>(slashSfxPath);
        sm.forgeHammerSFX = AssetDatabase.LoadAssetAtPath<AudioClip>(hammerSfxPath);
        sm.uiClickSFX = AssetDatabase.LoadAssetAtPath<AudioClip>(clickSfxPath);

        if (sm.bgmSource != null && sm.titleBGM != null)
        {
            sm.bgmSource.clip = sm.titleBGM;
        }

        EditorUtility.SetDirty(sm);
        EditorUtility.SetDirty(managers);
        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("Sound System Setup Complete: Assigned Japanese_Bgm tracks (Dream Sakura, Mysterious Kyoto, Mountain God's Shrine, Shamisen Samurai Rock, Voice of Evening Calm)!");
    }

    private static AudioClip LoadBgmClip(string primaryFile, string fallbackFile)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{JapaneseBgmFolder}/{primaryFile}");
        if (clip == null && !string.IsNullOrEmpty(fallbackFile))
        {
            clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{JapaneseBgmFolder}/{fallbackFile}");
        }
        return clip;
    }

    // Japanese Hirajoshi minor pentatonic (D3..A4): mystique koto + drone
    private static float[] GenerateTitleBGM(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        float[] notes = { 293.66f, 311.13f, 392.00f, 440.00f, 392.00f, 311.13f, 293.66f, 220.00f,
                          293.66f, 392.00f, 466.16f, 440.00f, 392.00f, 311.13f, 261.63f, 293.66f };
        float stepDur = duration / notes.Length;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            int step = Mathf.Min(notes.Length - 1, Mathf.FloorToInt(t / stepDur));
            float localT = t - step * stepDur;
            float freq = notes[step];

            // Plucked koto envelope + warm pad drone (D2 = 73.42 Hz, A2 = 110 Hz)
            float pluckEnv = Mathf.Exp(-localT * 4.5f);
            float koto = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f +
                          Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.25f +
                          Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.10f) * pluckEnv;

            float drone = (Mathf.Sin(2f * Mathf.PI * 73.42f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 110.0f * t)) * 0.18f;
            data[i] = Mathf.Clamp((koto * 0.45f) + drone, -0.95f, 0.95f);
        }
        return data;
    }

    // Rhythmic Shamisen + Taiko pulse for normal stage combat
    private static float[] GenerateCombatBGM(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        float[] riff = { 293.66f, 293.66f, 392.00f, 440.00f, 466.16f, 440.00f, 392.00f, 311.13f,
                         293.66f, 392.00f, 440.00f, 587.33f, 466.16f, 440.00f, 392.00f, 349.23f };
        float beatDur = duration / 32f; // 32 sixteenth-like steps

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            int step = Mathf.FloorToInt(t / beatDur);
            float localT = t - step * beatDur;
            float freq = riff[step % riff.Length];

            float shamisenEnv = Mathf.Exp(-localT * 9.0f);
            float shamisen = (Mathf.Sin(2f * Mathf.PI * freq * t) +
                              0.5f * Mathf.Sin(2f * Mathf.PI * freq * 2f * t) +
                              0.25f * Mathf.Sin(2f * Mathf.PI * freq * 3f * t)) * shamisenEnv * 0.32f;

            // Taiko drum on every 2 steps
            float taiko = 0f;
            if (step % 2 == 0)
            {
                float drumPitch = 95f * Mathf.Exp(-localT * 14f) + 52f;
                taiko = Mathf.Sin(2f * Mathf.PI * drumPitch * localT) * Mathf.Exp(-localT * 11f) * 0.45f;
            }

            float bass = Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t) * 0.16f;
            data[i] = Mathf.Clamp(shamisen + taiko + bass, -0.95f, 0.95f);
        }
        return data;
    }

    // Fast, aggressive minor pentatonic + heavy double-time Taiko for Boss fights
    private static float[] GenerateBossBGM(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        float[] bossNotes = { 329.63f, 349.23f, 440.00f, 493.88f, 523.25f, 493.88f, 440.00f, 349.23f,
                              329.63f, 440.00f, 493.88f, 659.25f, 587.33f, 523.25f, 493.88f, 349.23f };
        float stepDur = duration / 32f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            int step = Mathf.FloorToInt(t / stepDur);
            float localT = t - step * stepDur;
            float freq = bossNotes[step % bossNotes.Length];

            // Distorted/rich lead + heavy sub-taiko
            float rawLead = Mathf.Sin(2f * Mathf.PI * freq * t) + 0.6f * Mathf.Sin(2f * Mathf.PI * freq * 2f * t);
            float lead = (float)System.Math.Tanh(rawLead * 1.6f) * Mathf.Exp(-localT * 7.5f) * 0.35f;

            float drumPitch = 120f * Mathf.Exp(-localT * 18f) + 48f;
            float taiko = Mathf.Sin(2f * Mathf.PI * drumPitch * localT) * Mathf.Exp(-localT * 13f) * 0.48f;

            float lowDrone = Mathf.Sin(2f * Mathf.PI * 82.41f * t) * 0.20f;
            data[i] = Mathf.Clamp(lead + taiko + lowDrone, -0.95f, 0.95f);
        }
        return data;
    }

    // Warm, serene pentatonic resolution melody for Ending credits
    private static float[] GenerateEndingBGM(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        float[] melody = { 261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f, 440.00f, 392.00f,
                           329.63f, 392.00f, 440.00f, 392.00f, 329.63f, 293.66f, 261.63f, 261.63f };
        float stepDur = duration / melody.Length;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            int step = Mathf.Min(melody.Length - 1, Mathf.FloorToInt(t / stepDur));
            float localT = t - step * stepDur;
            float freq = melody[step];

            float env = Mathf.Sin(Mathf.Clamp01(localT / stepDur) * Mathf.PI) * 0.8f + Mathf.Exp(-localT * 3f) * 0.4f;
            float tone = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f +
                          Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.2f) * env * 0.35f;
            float pad = (Mathf.Sin(2f * Mathf.PI * 130.81f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 196.00f * t)) * 0.16f;
            data[i] = Mathf.Clamp(tone + pad, -0.95f, 0.95f);
        }
        return data;
    }

    // Crisp katana wind whoosh + metallic blade ring
    private static float[] GenerateSwordSlashSFX(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        System.Random rng = new System.Random(101);

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            float norm = t / duration;

            // Filtered noise whoosh + downward frequency sweep + metallic ring
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float whooshEnv = Mathf.Sin(Mathf.Pow(norm, 0.6f) * Mathf.PI) * Mathf.Exp(-t * 8f);
            float sweepFreq = Mathf.Lerp(1800f, 320f, norm);
            float sweep = Mathf.Sin(2f * Mathf.PI * sweepFreq * t) * Mathf.Exp(-t * 14f);
            float metalRing = (Mathf.Sin(2f * Mathf.PI * 2450f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 3820f * t)) * Mathf.Exp(-t * 22f);

            data[i] = Mathf.Clamp((noise * whooshEnv * 0.55f) + (sweep * 0.45f) + (metalRing * 0.25f), -0.95f, 0.95f);
        }
        return data;
    }

    // Ringing blacksmith anvil hammer strike
    private static float[] GenerateForgeHammerSFX(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];
        System.Random rng = new System.Random(202);

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;

            // Inharmonic anvil partials + transient impact
            float impact = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 65f);
            float ring1 = Mathf.Sin(2f * Mathf.PI * 1340f * t) * Mathf.Exp(-t * 7.5f);
            float ring2 = Mathf.Sin(2f * Mathf.PI * 2180f * t) * Mathf.Exp(-t * 11.0f);
            float ring3 = Mathf.Sin(2f * Mathf.PI * 3490f * t) * Mathf.Exp(-t * 16.0f);
            float body = Mathf.Sin(2f * Mathf.PI * 420f * t) * Mathf.Exp(-t * 24.0f);

            data[i] = Mathf.Clamp((impact * 0.5f) + (ring1 * 0.45f) + (ring2 * 0.30f) + (ring3 * 0.18f) + (body * 0.35f), -0.95f, 0.95f);
        }
        return data;
    }

    // Clean RPG button click
    private static float[] GenerateUIClickSFX(float duration)
    {
        int samples = Mathf.RoundToInt(duration * SampleRate);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / SampleRate;
            float pitch = Mathf.Lerp(1100f, 680f, t / duration);
            float env = Mathf.Exp(-t * 48f);
            float click = (Mathf.Sin(2f * Mathf.PI * pitch * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * pitch * 2f * t)) * env;
            data[i] = Mathf.Clamp(click * 0.65f, -0.95f, 0.95f);
        }
        return data;
    }

    private static void WriteWav(string filePath, float[] samples)
    {
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            int numSamples = samples.Length;
            int byteRate = SampleRate * 2; // 16-bit mono
            int dataSize = numSamples * 2;

            // RIFF header
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataSize);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));

            // fmt chunk
            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)1); // Mono
            bw.Write(SampleRate);
            bw.Write(byteRate);
            bw.Write((short)2); // Block align
            bw.Write((short)16); // Bits per sample

            // data chunk
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);

            for (int i = 0; i < numSamples; i++)
            {
                short val = (short)Mathf.Clamp(Mathf.RoundToInt(samples[i] * 32767f), short.MinValue, short.MaxValue);
                bw.Write(val);
            }
        }
    }
}
#endif
