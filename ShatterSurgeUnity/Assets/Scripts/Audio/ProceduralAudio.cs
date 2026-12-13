using UnityEngine;

namespace ShatterSurge
{
    public class ProceduralAudio : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private const int PoolSize = 8;

        private AudioSource[] _sources;
        private AudioSource _musicSource;
        private int _nextSource;

        private AudioClip[] _chimeClips;
        private AudioClip _glassShatterClip;
        private AudioClip _blockHitClip;
        private AudioClip _throwClip;
        private AudioClip _crashClip;
        private AudioClip _powerUpClip;
        private AudioClip _uiClickClip;
        private AudioClip _tickClip;
        private AudioClip _explosionClip;
        private AudioClip _critClip;
        private AudioClip _feverClip;
        private AudioClip _bossHitClip;
        private AudioClip _bossWarnClip;
        private AudioClip _ambientLoopClip;

        private static readonly float[] PentatonicHz = new float[]
        {
            523.25f, // C5
            587.33f, // D5
            659.25f, // E5
            783.99f, // G5
            880.00f, // A5
            1046.50f, // C6
            1174.66f, // D6
            1318.51f  // E6
        };

        private bool _initialized;

        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            _sources = new AudioSource[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                AudioSource src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                _sources[i] = src;
            }

            _chimeClips = new AudioClip[PentatonicHz.Length];
            for (int i = 0; i < PentatonicHz.Length; i++)
            {
                _chimeClips[i] = BuildChimeClip("Chime_" + i, PentatonicHz[i]);
            }

            _glassShatterClip = BuildGlassShatterClip();
            _blockHitClip = BuildBlockHitClip();
            _throwClip = BuildThrowClip();
            _crashClip = BuildCrashClip();
            _powerUpClip = BuildPowerUpClip();
            _uiClickClip = BuildUiClickClip();
            _tickClip = BuildTickClip();
            _explosionClip = BuildExplosionClip();
            _critClip = BuildCritClip();
            _feverClip = BuildFeverClip();
            _bossHitClip = BuildBossHitClip();
            _bossWarnClip = BuildBossWarnClip();
            _ambientLoopClip = BuildAmbientMusicLoop();

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.clip = _ambientLoopClip;
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _musicSource.spatialBlend = 0f;
            _musicSource.volume = 0.16f;
            RefreshMusicState();
        }

        public void RefreshMusicState()
        {
            if (!_initialized || _musicSource == null) return;
            if (SaveSystem.MusicEnabled)
            {
                if (!_musicSource.isPlaying) _musicSource.Play();
            }
            else
            {
                if (_musicSource.isPlaying) _musicSource.Stop();
            }
        }

        public void UpdateMusicMood(GamePhase phase, bool feverActive, bool bossActive, float dt)
        {
            if (!_initialized || _musicSource == null) return;
            float musicVolSetting = SaveSystem.MusicVolume;
            if (!SaveSystem.MusicEnabled || musicVolSetting <= 0.01f)
            {
                if (_musicSource.isPlaying) _musicSource.Stop();
                return;
            }
            if (!_musicSource.isPlaying) _musicSource.Play();

            float baseVol = phase == GamePhase.Playing ? (feverActive ? 0.30f : 0.24f)
                          : (phase == GamePhase.MainMenu ? 0.16f : 0.07f);
            float targetVol = baseVol * musicVolSetting;
            float targetPitch = feverActive ? 1.09f : (bossActive ? 1.04f : 1.0f);

            _musicSource.volume = Mathf.Lerp(_musicSource.volume, targetVol, dt * 4f);
            _musicSource.pitch = Mathf.Lerp(_musicSource.pitch, targetPitch, dt * 4f);
        }

        public void PlayPrismChime(int streakIndex)
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            int idx = Mathf.Clamp(streakIndex, 0, _chimeClips.Length - 1);
            PlayOneShot(_chimeClips[idx], 0.42f, Random.Range(0.98f, 1.02f));
        }

        public void PlayGlassShatter(float pitch = 1.0f)
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_glassShatterClip, 0.46f, pitch * Random.Range(0.94f, 1.08f));
        }

        public void PlayBlockHit(int remainingHp)
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            float pitch = Mathf.Clamp(1.35f - remainingHp * 0.04f, 0.78f, 1.35f);
            PlayOneShot(_blockHitClip, 0.38f, pitch);
        }

        public void PlayThrow(int multiBallCount)
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            float pitch = 1.0f + (multiBallCount - 1) * 0.04f;
            PlayOneShot(_throwClip, 0.24f, pitch * Random.Range(0.96f, 1.04f));
        }

        public void PlayCrash()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_crashClip, 0.65f, Random.Range(0.95f, 1.03f));
        }

        public void PlayPowerUp()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_powerUpClip, 0.50f, 1.0f);
        }

        public void PlayExplosion()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_explosionClip, 0.62f, Random.Range(0.95f, 1.05f));
        }

        public void PlayCrit()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_critClip, 0.44f, Random.Range(0.98f, 1.04f));
        }

        public void PlayFever()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_feverClip, 0.55f, 1.0f);
        }

        public void PlayBossHit()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_bossHitClip, 0.46f, Random.Range(0.94f, 1.06f));
        }

        public void PlayBossWarn()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_bossWarnClip, 0.50f, 1.0f);
        }

        public void PlayUiClick()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_uiClickClip, 0.30f, 1.0f);
        }

        public void PlayTick(float pitch = 1.0f)
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_tickClip, 0.25f, pitch);
        }

        public void PlayVictory()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_feverClip, 0.60f, 1.06f);
        }

        public void PlayDefeat()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_crashClip, 0.50f, 0.78f);
        }

        public void PlaySabotage()
        {
            if (!SaveSystem.SoundEnabled || !_initialized) return;
            PlayOneShot(_bossWarnClip, 0.45f, 1.25f);
        }

        private void PlayOneShot(AudioClip clip, float volume, float pitch)
        {
            float sfxVol = SaveSystem.SfxVolume;
            if (clip == null || _sources == null || sfxVol <= 0.01f) return;
            AudioSource src = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Length;
            src.pitch = pitch;
            src.PlayOneShot(clip, volume * sfxVol);
        }

        private AudioClip BuildChimeClip(string clipName, float freq)
        {
            float duration = 0.42f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 8.5f);
                float attack = Mathf.Clamp01(t / 0.008f);
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f
                           + Mathf.Sin(2f * Mathf.PI * (freq * 2f) * t) * 0.25f * Mathf.Exp(-t * 14f)
                           + Mathf.Sin(2f * Mathf.PI * (freq * 3f) * t) * 0.10f * Mathf.Exp(-t * 20f);
                data[i] = wave * env * attack;
            }

            AudioClip clip = AudioClip.Create(clipName, len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildGlassShatterClip()
        {
            float duration = 0.28f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            System.Random rng = new System.Random(1024);
            float prev = 0f;

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 15f);
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                float hp = (white - prev) * 0.55f;
                prev = white;

                float sparkle = Mathf.Sin(2f * Mathf.PI * 2400f * t) * 0.25f * Mathf.Exp(-t * 22f)
                              + Mathf.Sin(2f * Mathf.PI * 3750f * t) * 0.20f * Mathf.Exp(-t * 28f);

                data[i] = Mathf.Clamp((hp * 0.7f + sparkle) * env, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("GlassShatter", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildBlockHitClip()
        {
            float duration = 0.14f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 26f);
                float f = Mathf.Lerp(920f, 440f, Mathf.Clamp01(t / 0.08f));
                float tone = Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f
                           + Mathf.Sin(2f * Mathf.PI * 1850f * t) * 0.25f * Mathf.Exp(-t * 45f);
                data[i] = tone * env;
            }

            AudioClip clip = AudioClip.Create("BlockHit", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildThrowClip()
        {
            float duration = 0.09f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Sin(Mathf.PI * (t / duration));
                float f = Mathf.Lerp(320f, 160f, t / duration);
                data[i] = Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.45f;
            }

            AudioClip clip = AudioClip.Create("Throw", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildCrashClip()
        {
            float duration = 0.45f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            System.Random rng = new System.Random(9001);

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float thump = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(130f, 42f, Mathf.Clamp01(t / 0.2f)) * t) * Mathf.Exp(-t * 7.5f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 11f) * 0.45f;
                data[i] = Mathf.Clamp(thump * 0.85f + noise, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("Crash", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildPowerUpClip()
        {
            float duration = 0.55f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            float[] chord = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float sum = 0f;
                for (int c = 0; c < chord.Length; c++)
                {
                    float start = c * 0.06f;
                    if (t >= start)
                    {
                        float lt = t - start;
                        float env = Mathf.Exp(-lt * 6.5f) * Mathf.Clamp01(lt / 0.01f);
                        sum += Mathf.Sin(2f * Mathf.PI * chord[c] * lt) * env * 0.30f;
                    }
                }
                data[i] = Mathf.Clamp(sum, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("PowerUp", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildExplosionClip()
        {
            float duration = 0.52f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            System.Random rng = new System.Random(4242);

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float sub = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(160f, 36f, Mathf.Clamp01(t / 0.25f)) * t) * Mathf.Exp(-t * 6.0f);
                float rumble = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 8.5f) * 0.55f;
                data[i] = Mathf.Clamp(sub * 0.9f + rumble, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("Explosion", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildCritClip()
        {
            float duration = 0.22f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 14f) * Mathf.Clamp01(t / 0.004f);
                float s = Mathf.Sin(2f * Mathf.PI * 1567.98f * t) * 0.55f
                        + Mathf.Sin(2f * Mathf.PI * 2349.32f * t) * 0.35f;
                data[i] = s * env;
            }

            AudioClip clip = AudioClip.Create("CritHit", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildFeverClip()
        {
            float duration = 0.72f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            float[] notes = new float[] { 523.25f, 659.25f, 783.99f, 987.77f, 1046.50f, 1318.51f };

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float sum = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float start = n * 0.055f;
                    if (t >= start)
                    {
                        float lt = t - start;
                        float env = Mathf.Exp(-lt * 5.2f) * Mathf.Clamp01(lt / 0.01f);
                        sum += Mathf.Sin(2f * Mathf.PI * notes[n] * lt) * env * 0.26f;
                    }
                }
                data[i] = Mathf.Clamp(sum, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("FeverTrigger", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildBossHitClip()
        {
            float duration = 0.24f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 14f);
                float wave = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.5f
                           + Mathf.Sin(2f * Mathf.PI * 330f * t) * 0.3f
                           + Mathf.Sin(2f * Mathf.PI * 660f * t) * 0.2f * Mathf.Exp(-t * 25f);
                data[i] = wave * env;
            }

            AudioClip clip = AudioClip.Create("BossHit", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildBossWarnClip()
        {
            float duration = 0.50f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                float pulse = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 6f * t);
                float env = Mathf.Sin(Mathf.PI * (t / duration));
                float horn = Mathf.Sin(2f * Mathf.PI * 130.81f * t) * 0.6f
                           + Mathf.Sin(2f * Mathf.PI * 196.00f * t) * 0.3f;
                data[i] = horn * pulse * env;
            }

            AudioClip clip = AudioClip.Create("BossWarn", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildAmbientMusicLoop()
        {
            // Seamless 4.0s loop (integer cycle counts for bass & arp notes)
            const float duration = 4.0f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];

            // 8 half-second steps over C minor / pentatonic pulse
            float[] arpNotes = new float[]
            {
                261.63f, 311.13f, 392.00f, 523.25f,
                233.08f, 311.13f, 392.00f, 466.16f
            };
            float[] bassNotes = new float[] { 65.41f, 65.41f, 77.78f, 77.78f, 58.27f, 58.27f, 65.41f, 77.78f };

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                int step = Mathf.Min(7, Mathf.FloorToInt(t / 0.5f));
                float stepT = t - step * 0.5f;

                float arpEnv = Mathf.Clamp01(stepT / 0.02f) * Mathf.Exp(-stepT * 4.5f);
                float arp = Mathf.Sin(2f * Mathf.PI * arpNotes[step] * t) * arpEnv * 0.30f;

                float bassEnv = Mathf.Clamp01(stepT / 0.04f) * Mathf.Clamp01((0.5f - stepT) / 0.05f);
                float bass = Mathf.Sin(2f * Mathf.PI * bassNotes[step] * t) * bassEnv * 0.42f;

                float pad = Mathf.Sin(2f * Mathf.PI * 130.81f * t) * 0.14f
                          + Mathf.Sin(2f * Mathf.PI * 196.00f * t) * 0.10f;

                data[i] = Mathf.Clamp(arp + bass + pad, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create("AmbientSynthLoop", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildUiClickClip()
        {
            float duration = 0.05f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                data[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * Mathf.Exp(-t * 55f) * 0.5f;
            }
            AudioClip clip = AudioClip.Create("UiClick", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildTickClip()
        {
            float duration = 0.07f;
            int len = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / SampleRate;
                data[i] = Mathf.Sin(2f * Mathf.PI * 1120f * t) * Mathf.Exp(-t * 42f) * 0.5f;
            }
            AudioClip clip = AudioClip.Create("Tick", len, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
