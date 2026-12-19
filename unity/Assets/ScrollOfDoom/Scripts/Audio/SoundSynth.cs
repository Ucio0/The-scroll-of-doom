using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace ScrollOfDoom
{
    /// All sound is synthesized (no audio files), ported from js/audio.js (WebAudio).
    /// Oscillators and filtered noise are mixed on the audio thread in OnAudioFilterRead into
    /// three buses (effects, music, ambience) under a master volume. Volumes are 0-100 and saved.
    [RequireComponent(typeof(AudioSource))]
    public class SoundSynth : MonoBehaviour
    {
        public const string PrefsKey = "scrollOfDoom.sound.v1";
        public static SoundSynth I { get; private set; }

        [Serializable] class Volumes { public int master = 70, sfx = 80, music = 40, ambient = 30; }
        Volumes vol = new Volumes();

        enum Bus { Sfx, Music, Ambient }
        enum Wave { Sine, Square, Triangle, Saw }
        enum Filter { Bandpass, Lowpass, Highpass }

        class Voice
        {
            public bool noise;
            public Wave wave;
            public Filter filter;
            public double freq, slide, sweep, q = 1, dur, delay;
            public float gain;
            public Bus bus;
            // runtime (audio thread)
            public long start = -1;
            public double phase;
            public double b0, b1, b2, a1, a2, x1, x2, y1, y2;
        }

        readonly ConcurrentQueue<Voice> pending = new ConcurrentQueue<Voice>();
        readonly List<Voice> active = new List<Voice>();
        readonly System.Random mainRng = new System.Random();
        readonly System.Random audioRng = new System.Random(1234);
        int sampleRate = 48000;
        long clock;                       // samples rendered so far (audio thread)
        float[] busSfx = new float[0], busMusic = new float[0], busAmb = new float[0];

        // target gains written on the main thread, smoothed on the audio thread
        volatile float tMaster, tSfx, tMusic, tAmb;
        float cMaster, cSfx, cMusic, cAmb;
        volatile bool musicOn, ambientOn;
        long nextMusicAt = -1, nextClackAt = -1;
        int step;

        public int Master => vol.master;
        public int Sfx => vol.sfx;
        public int Music => vol.music;
        public int Ambient => vol.ambient;

        public static SoundSynth Ensure()
        {
            if (I) return I;
            var go = new GameObject("Sound Synth");
            DontDestroyOnLoad(go);
            return go.AddComponent<SoundSynth>();
        }

        void Awake()
        {
            if (I && I != this) { Destroy(gameObject); return; }
            I = this;
            try
            {
                var raw = PlayerPrefs.GetString(PrefsKey, "");
                if (!string.IsNullOrEmpty(raw)) JsonUtility.FromJsonOverwrite(raw, vol);
            }
            catch (Exception) { /* ignore a broken setting */ }
            sampleRate = AudioSettings.outputSampleRate;
            ApplyVolumes();
            cMaster = tMaster; cSfx = tSfx; cMusic = tMusic; cAmb = tAmb;

            // OnAudioFilterRead needs a playing source: loop a silent one-second clip and replace its samples.
            var src = GetComponent<AudioSource>();
            src.clip = AudioClip.Create("SynthCarrier", sampleRate, 1, sampleRate, false);
            src.loop = true;
            src.spatialBlend = 0;
            src.playOnAwake = false;
            src.Play();
        }

        void ApplyVolumes()
        {
            float Sq(int v) => (v / 100f) * (v / 100f);
            tMaster = Sq(vol.master);
            tSfx = Sq(vol.sfx);
            tMusic = Sq(vol.music) * 0.5f;
            tAmb = Sq(vol.ambient) * 0.5f;
        }

        public int Get(string kind) => kind switch { "master" => vol.master, "sfx" => vol.sfx, "music" => vol.music, _ => vol.ambient };

        public void Set(string kind, float v)
        {
            int x = Mathf.Clamp(Mathf.RoundToInt(v), 0, 100);
            switch (kind)
            {
                case "master": vol.master = x; break;
                case "sfx": vol.sfx = x; break;
                case "music": vol.music = x; break;
                default: vol.ambient = x; break;
            }
            ApplyVolumes();
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(vol));
        }

        public void StartMusic() => musicOn = true;
        public void StopMusic() => musicOn = false;
        public void StartAmbient() => ambientOn = true;
        public void StopAmbient() => ambientOn = false;

        // ------------------------------------------------------------ primitives (main thread)

        void Tone(double freq, double dur, Wave type = Wave.Sine, float v = 0.3f, double slide = 0, double delay = 0, Bus bus = Bus.Sfx) =>
            pending.Enqueue(new Voice { wave = type, freq = freq, dur = dur, gain = v, slide = slide, delay = delay, bus = bus });

        void Noise(double dur, float v = 0.2f, double freq = 1000, double q = 1, Filter type = Filter.Bandpass, double delay = 0, double sweep = 0, Bus bus = Bus.Sfx) =>
            pending.Enqueue(new Voice { noise = true, dur = dur, gain = v, freq = freq, q = q, filter = type, delay = delay, sweep = sweep, bus = bus });

        // ------------------------------------------------------------ sound effects

        public static void Play(string name)
        {
            if (!I || I.vol.master <= 0 || I.vol.sfx <= 0) return;
            I.PlayInternal(name);
        }

        void PlayInternal(string name)
        {
            switch (name)
            {
                case "scroll": Noise(0.16, freq: 700, sweep: 2500, q: 0.8, v: 0.35f); Tone(300, 0.08, Wave.Triangle, slide: 200, v: 0.12f); break;
                case "deny": Tone(160, 0.14, Wave.Square, 0.12f, -40); Tone(130, 0.14, Wave.Square, 0.12f, delay: 0.12); break;
                case "coin": Tone(988, 0.07, Wave.Square, 0.1f); Tone(1319, 0.18, Wave.Square, 0.1f, delay: 0.07); break;
                case "good": Arp(new[] { 523.0, 659, 784 }, 0.16, Wave.Triangle, 0.18f, 0.06); break;
                case "bad": Tone(220, 0.3, Wave.Saw, 0.14f, -120); break;
                case "loved": Arp(new[] { 659.0, 784, 988, 1319 }, 0.15, Wave.Triangle, 0.2f, 0.07); break;
                case "boss": Tone(110, 0.5, Wave.Saw, 0.2f, -30); Tone(104, 0.5, Wave.Saw, 0.2f, -30, 0.25); break;
                case "reply": Tone(880, 0.1, Wave.Sine, 0.2f); Tone(1175, 0.2, Wave.Sine, 0.2f, delay: 0.1); break;
                case "send": Noise(0.2, freq: 1500, sweep: 3000, q: 2, v: 0.2f); Tone(600, 0.15, Wave.Sine, 0.15f, 500); break;
                case "click": Tone(1200, 0.04, Wave.Square, 0.08f); break;
                case "cell": Tone(800 + mainRng.NextDouble() * 200, 0.05, Wave.Square, 0.08f); Noise(0.03, freq: 3000, v: 0.1f); break;
                case "workStart": Tone(392, 0.2, Wave.Saw, 0.12f, -150); Tone(262, 0.4, Wave.Saw, 0.12f, -80, 0.2); break;
                case "workDone": Arp(new[] { 392.0, 523, 659, 784 }, 0.18, Wave.Triangle, 0.2f, 0.08); break;
                case "buy": Tone(1047, 0.06, Wave.Square, 0.1f); Tone(1568, 0.06, Wave.Square, 0.1f, delay: 0.06); Tone(2093, 0.2, Wave.Square, 0.1f, delay: 0.12); break;
                case "lowBattery": Tone(880, 0.1, Wave.Square, 0.1f); Tone(880, 0.1, Wave.Square, 0.1f, delay: 0.2); break;
                case "dead":
                    double[] fs = { 440, 330, 247, 165 };
                    for (int i = 0; i < fs.Length; i++) Tone(fs[i], 0.3, Wave.Saw, 0.15f, -30, i * 0.18);
                    break;
                case "blink": Noise(0.08, freq: 300, type: Filter.Lowpass, v: 0.15f); break;
                case "thump": Tone(70, 0.3, Wave.Sine, 0.4f, -30); break;
                case "pageOpen": Noise(0.25, freq: 500, sweep: 1500, q: 1, v: 0.15f); break;
                case "footstep": Noise(0.07, freq: 220, type: Filter.Lowpass, v: 0.35f); break;
                case "chair": Noise(0.5, freq: 400, sweep: -150, q: 6, v: 0.2f); Tone(90, 0.4, Wave.Sine, 0.3f, -30, 0.4); break;
                case "phoneOn": Arp(new[] { 523.0, 784, 1047 }, 0.25, Wave.Sine, 0.2f, 0.1); break;
            }
        }

        void Arp(double[] freqs, double dur, Wave w, float v, double gap)
        {
            for (int i = 0; i < freqs.Length; i++) Tone(freqs[i], dur, w, v, delay: i * gap);
        }

        // ------------------------------------------------------------ music + ambience (audio thread)

        static readonly int[][] Chords = { new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 55, 59, 62 } };
        const double Beat = 0.42;
        static double Mtof(int n) => 440 * Math.Pow(2, (n - 69) / 12.0);

        // slow, slightly sad office lo-fi loop (Am - F - C - G)
        void MusicStep(long at)
        {
            int bar = (step / 8) % Chords.Length, i = step % 8;
            var chord = Chords[bar];
            if (i == 0) foreach (var n in chord) AddNow(new Voice { wave = Wave.Triangle, freq = Mtof(n), dur = Beat * 7, gain = 0.09f, bus = Bus.Music }, at);
            if (i == 0 || i == 4) AddNow(new Voice { wave = Wave.Sine, freq = Mtof(chord[0] - 12), dur = Beat * 2, gain = 0.22f, bus = Bus.Music }, at);
            if (i % 2 == 1) AddNow(new Voice { wave = Wave.Sine, freq = Mtof(chord[(i >> 1) % 3] + 12), dur = Beat * 1.2, gain = 0.07f, bus = Bus.Music }, at);
            if (i == 2 || i == 6) AddNow(new Voice { noise = true, dur = 0.05, freq = 7000, filter = Filter.Highpass, gain = 0.05f, bus = Bus.Music }, at);
            if (i == 0 || i == 4) AddNow(new Voice { noise = true, dur = 0.1, freq = 120, filter = Filter.Lowpass, gain = 0.5f, bus = Bus.Music }, at);
            step++;
        }

        // occasional keyboard clacks
        void Clack(long at)
        {
            int n = 2 + audioRng.Next(6);
            double t = 0;
            for (int i = 0; i < n; i++)
            {
                AddNow(new Voice { noise = true, dur = 0.025, freq = 2500 + audioRng.NextDouble() * 1500, q = 3, gain = 0.18f, bus = Bus.Ambient }, at + (long)(t * sampleRate));
                t += 0.08 + audioRng.NextDouble() * 0.1;
            }
        }

        void AddNow(Voice v, long at) { v.start = at; active.Add(v); }

        // ------------------------------------------------------------ mixing

        void OnAudioFilterRead(float[] data, int channels)
        {
            int frames = data.Length / channels;
            if (busSfx.Length < frames) { busSfx = new float[frames]; busMusic = new float[frames]; busAmb = new float[frames]; }
            Array.Clear(busSfx, 0, frames); Array.Clear(busMusic, 0, frames); Array.Clear(busAmb, 0, frames);
            long end = clock + frames;

            while (pending.TryDequeue(out var v)) { v.start = clock + (long)(v.delay * sampleRate); active.Add(v); }

            if (musicOn)
            {
                if (nextMusicAt < clock) nextMusicAt = clock;
                while (nextMusicAt < end) { MusicStep(nextMusicAt); nextMusicAt += (long)(Beat * sampleRate); }
            }
            else nextMusicAt = -1;

            if (ambientOn)
            {
                if (nextClackAt < clock) nextClackAt = clock;
                while (nextClackAt < end) { Clack(nextClackAt); nextClackAt += (long)((1.5 + audioRng.NextDouble() * 5) * sampleRate); }
            }
            else nextClackAt = -1;

            for (int k = active.Count - 1; k >= 0; k--)
            {
                var v = active[k];
                var buf = v.bus == Bus.Sfx ? busSfx : v.bus == Bus.Music ? busMusic : busAmb;
                if (Render(v, buf, frames)) active.RemoveAt(k);
            }

            float smooth = 1f - Mathf.Exp(-1f / (0.02f * sampleRate));
            for (int i = 0; i < frames; i++)
            {
                cMaster += (tMaster - cMaster) * smooth; cSfx += (tSfx - cSfx) * smooth;
                cMusic += (tMusic - cMusic) * smooth; cAmb += (tAmb - cAmb) * smooth;
                float s = cMaster * (busSfx[i] * cSfx + busMusic[i] * cMusic + busAmb[i] * cAmb);
                s = Mathf.Clamp(s, -1f, 1f);
                for (int c = 0; c < channels; c++) data[i * channels + c] = s;
            }
            clock = end;
        }

        /// Renders one voice into the bus; returns true when it has finished.
        bool Render(Voice v, float[] buf, int frames)
        {
            double sr = sampleRate;
            int first = (int)Math.Max(0, v.start - clock);
            if (first >= frames) return false;
            double endT = v.dur + 0.05;
            for (int i = first; i < frames; i++)
            {
                double t = (clock + i - v.start) / sr;
                if (t > endT) return true;
                double s;
                if (v.noise)
                {
                    if (((clock + i - v.start) & 15) == 0 || v.b0 == 0) SetFilter(v, t);
                    double x = audioRng.NextDouble() * 2 - 1;
                    double y = v.b0 * x + v.b1 * v.x1 + v.b2 * v.x2 - v.a1 * v.y1 - v.a2 * v.y2;
                    v.x2 = v.x1; v.x1 = x; v.y2 = v.y1; v.y1 = y;
                    double g = v.gain * Math.Pow(0.0001 / v.gain, Math.Min(1, t / v.dur));
                    s = y * g;
                }
                else
                {
                    double f = v.freq;
                    if (v.slide != 0) f = v.freq * Math.Pow(Math.Max(20, v.freq + v.slide) / v.freq, Math.Min(1, t / v.dur));
                    v.phase += f / sr; v.phase -= Math.Floor(v.phase);
                    double p = v.phase, osc;
                    switch (v.wave)
                    {
                        case Wave.Square: osc = p < 0.5 ? 1 : -1; break;
                        case Wave.Triangle: osc = 1 - 4 * Math.Abs(p - 0.5); break;
                        case Wave.Saw: osc = 2 * p - 1; break;
                        default: osc = Math.Sin(2 * Math.PI * p); break;
                    }
                    // WebAudio envelope: 0.0001 -> gain in 10 ms, then exponential decay to 0.0001 at `dur`
                    double g;
                    if (t < 0.01) g = 0.0001 * Math.Pow(v.gain / 0.0001, t / 0.01);
                    else g = v.gain * Math.Pow(0.0001 / v.gain, Math.Min(1, (t - 0.01) / Math.Max(0.001, v.dur - 0.01)));
                    s = osc * g;
                }
                buf[i] += (float)s;
            }
            return false;
        }

        void SetFilter(Voice v, double t)
        {
            double f = v.freq;
            if (v.sweep != 0) f = v.freq * Math.Pow(Math.Max(40, v.freq + v.sweep) / v.freq, Math.Min(1, t / v.dur));
            f = Math.Min(f, sampleRate * 0.45);
            double w0 = 2 * Math.PI * f / sampleRate, cos = Math.Cos(w0);
            // WebAudio uses Q in dB for low/high-pass and linear Q for band-pass
            double q = v.filter == Filter.Bandpass ? v.q : Math.Pow(10, v.q / 20);
            double alpha = Math.Sin(w0) / (2 * Math.Max(0.0001, q));
            double a0 = 1 + alpha, b0, b1, b2;
            switch (v.filter)
            {
                case Filter.Lowpass: b0 = (1 - cos) / 2; b1 = 1 - cos; b2 = b0; break;
                case Filter.Highpass: b0 = (1 + cos) / 2; b1 = -(1 + cos); b2 = b0; break;
                default: b0 = alpha; b1 = 0; b2 = -alpha; break;
            }
            v.b0 = b0 / a0; v.b1 = b1 / a0; v.b2 = b2 / a0; v.a1 = -2 * cos / a0; v.a2 = (1 - alpha) / a0;
        }
    }
}
