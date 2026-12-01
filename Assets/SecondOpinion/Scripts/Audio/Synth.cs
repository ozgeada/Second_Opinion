// Second Opinion - procedural music and sound, synthesised live on the audio thread.
// No audio files: oscillators, noise, filters and a small reverb, ported from the web demo.
// Sits on the camera next to the AudioListener; OnAudioFilterRead adds our mix.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class Synth : MonoBehaviour
    {
        public static Synth I;

        // ---------- main-thread API ----------
        public static void Sfx(string name) { if (I != null) lock (I.lk) I.sfxQ.Add(name); }
        public static void Music(string name) { if (I != null) lock (I.lk) { if (I.wantTrack != name) { I.wantTrack = name; I.trackDirty = true; } } }
        public static void Rain(float level, bool muffled) { if (I != null) { I.rainLevelT = level; I.rainCutT = muffled ? 500f : 1500f; } }
        public static void Layers(bool pulse, bool tick) { if (I != null) { I.layerPulse = pulse; I.layerTick = tick; } }
        public static bool On { get { return I == null || I.on; } }
        public static bool Toggle() { if (I == null) return false; I.on = !I.on; return I.on; }
        public static void SetOn(bool v) { if (I != null) I.on = v; }

        // ---------- state shared with the audio thread ----------
        readonly object lk = new object();
        readonly List<string> sfxQ = new List<string>();
        readonly List<string> local = new List<string>();
        string wantTrack = "none"; bool trackDirty;
        volatile bool on = true, layerPulse, layerTick;
        volatile float rainLevelT, rainCutT = 1400f;

        int sr = 48000;
        long now;                       // samples since start (audio thread)
        readonly System.Random rng = new System.Random(20261201);
        float master = 0.9f, rainLevel, rainCut = 1400f, rl1, rl2, rainK;
        string track = "none"; int step; long nextStep;

        static readonly float[] SIN = MakeSin();
        static float[] MakeSin() { float[] t = new float[1025]; for (int i = 0; i <= 1024; i++) t[i] = (float)Math.Sin(i / 1024.0 * Math.PI * 2.0); return t; }

        enum Wave { Sine, Tri, Square, Saw, Noise }
        enum FType { None, Low, High, Band }
        class Voice
        {
            public bool active; public long delay; public Wave wave; public double phase, freq, glideK = 1;
            public long t, dur, att; public float env, gain, kA, kD; public int bus;
            public FType ft; public float b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public long nlen;
        }
        readonly Voice[] voices = new Voice[128];

        // reverb
        readonly float[][] comb = new float[4][]; readonly int[] combI = new int[4]; readonly float[] combLp = new float[4];
        readonly float[][] ap = new float[2][]; readonly int[] apI = new int[2];

        void Awake()
        {
            I = this;
            sr = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
            for (int i = 0; i < voices.Length; i++) voices[i] = new Voice();
            int[] cd = { 1557, 1617, 1491, 1422 }; int[] ad = { 225, 556 };
            for (int i = 0; i < 4; i++) comb[i] = new float[Mathf.Max(8, cd[i] * sr / 44100)];
            for (int i = 0; i < 2; i++) ap[i] = new float[Mathf.Max(8, ad[i] * sr / 44100)];
        }
        void OnDestroy() { if (I == this) I = null; }

        static double Midi(double n) { return 440.0 * Math.Pow(2.0, (n - 69.0) / 12.0); }

        // ---------- voice creation (audio thread) ----------
        Voice Free()
        {
            Voice best = null; long oldest = -1;
            foreach (Voice v in voices) { if (!v.active) return v; if (v.t > oldest) { oldest = v.t; best = v; } }
            return best;
        }
        void SetFilter(Voice v, FType type, double f, double q)
        {
            v.ft = type; v.x1 = v.x2 = v.y1 = v.y2 = 0;
            if (type == FType.None) return;
            f = Math.Min(f, sr * 0.45); double w = 2 * Math.PI * f / sr, cs = Math.Cos(w), sn = Math.Sin(w), alpha = sn / (2 * Math.Max(0.05, q));
            double b0, b1, b2, a0 = 1 + alpha, a1 = -2 * cs, a2 = 1 - alpha;
            if (type == FType.Low) { b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2; }
            else if (type == FType.High) { b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = (1 + cs) / 2; }
            else { b0 = alpha; b1 = 0; b2 = -alpha; }
            v.b0 = (float)(b0 / a0); v.b1 = (float)(b1 / a0); v.b2 = (float)(b2 / a0); v.a1 = (float)(a1 / a0); v.a2 = (float)(a2 / a0);
        }
        /// <summary>An oscillator note with an exponential attack and decay (WebAudio-style).</summary>
        void Tone(double delaySec, double freq, double dur, Wave wave, float gain, double attack = 0.01, int bus = 0, double filter = 0, double detune = 0, double glide = 0)
        {
            Voice v = Free(); if (v == null) return;
            v.active = true; v.delay = (long)(delaySec * sr); v.wave = wave; v.phase = 0;
            v.freq = freq * Math.Pow(2, detune / 1200.0);
            v.dur = Math.Max(2, (long)(dur * sr)); v.att = Math.Max(1, Math.Min(v.dur - 1, (long)(attack * sr)));
            v.t = 0; v.gain = gain; v.env = 0.0001f; v.bus = bus;
            v.kA = (float)Math.Pow(gain / 0.0001, 1.0 / v.att);
            v.kD = (float)Math.Pow(0.0001 / gain, 1.0 / Math.Max(1, v.dur - v.att));
            v.glideK = glide > 0 ? Math.Pow(glide / v.freq, 1.0 / v.dur) : 1.0;
            SetFilter(v, filter > 0 ? FType.Low : FType.None, filter, 0.707);
        }
        /// <summary>A short burst of filtered noise that fades out linearly.</summary>
        void Noise(double delaySec, double dur, double freq, double q, float gain, FType type = FType.Band)
        {
            Voice v = Free(); if (v == null) return;
            v.active = true; v.delay = (long)(delaySec * sr); v.wave = Wave.Noise; v.t = 0; v.nlen = Math.Max(1, (long)(dur * sr)); v.dur = v.nlen; v.att = 1;
            v.gain = gain; v.env = gain; v.bus = 1;
            SetFilter(v, type, freq, q);
        }
        void Piano(double d, int n, double dur, float vel) { Tone(d, Midi(n), dur, Wave.Tri, vel, 0.01, 0, 2600); Tone(d, Midi(n + 12), dur * 0.6, Wave.Sine, vel * 0.25f); }

        // ---------- tracks ----------
        static readonly int[][] FLATC = { new[] { 57, 60, 64, 69 }, new[] { 53, 57, 60, 65 }, new[] { 48, 52, 55, 60 }, new[] { 55, 59, 62, 67 } };
        static readonly int[][] DESKC = { new[] { 62, 65, 69, 72 }, new[] { 55, 59, 62, 65 }, new[] { 60, 64, 67, 71 }, new[] { 57, 60, 64, 67 } };
        static readonly int[] SQ_ROOTS = { 48, 53, 55, 48, 45, 53, 55, 48 }, SQ_MEL = { 64, 65, 67, 64, 60, 62, 59, 60 };
        static readonly int[] PH_MEL = { 72, 0, 76, 79, 0, 77, 76, 74, 72, 0, 74, 76, 0, 72, 69, 0 }, PH_B = { 0, 5, 7, 0 };
        static readonly int[] CARE_R = { 53, 48, 50, 55, 53, 48, 55, 48 };

        double Spb(string tr)
        {
            switch (tr)
            {
                case "flat": return 60.0 / 66.0 / 2.0;
                case "square": return 60.0 / 104.0;
                case "desk": return 60.0 / 76.0 / 2.0;
                case "pharmacy": return 60.0 / 120.0 / 2.0;
                case "care": return 60.0 / 84.0;
                case "alex": return 0.25;
                case "daniel": return 0.5;
                case "evening": return 60.0 / 58.0 / 2.0;
                default: return 1.0;
            }
        }
        int Len(string tr)
        {
            switch (tr) { case "flat": case "evening": return 64; case "square": case "care": return 24; case "desk": case "pharmacy": return 32; case "alex": return 16; case "daniel": return 8; default: return 1; }
        }
        void Play(string tr, int s)
        {
            double spb = Spb(tr);
            switch (tr)
            {
                case "flat":
                case "evening":
                    {
                        int[] ch = FLATC[(s / 8) % 4]; int i = s % 8;
                        int lower = tr == "evening" ? 12 : 0;
                        if (i < 4 || i == 5) Piano(0, ch[i % 4] - (i == 0 ? 12 : 0) - lower, 1.6, i == 0 ? 0.14f : 0.1f);
                        if (s % 32 == 28) { Piano(0, 76 - lower, 0.4, 0.12f); Piano(spb, 76 - lower, 0.4, 0.12f); Piano(spb * 2, 81 - lower, 1.8, 0.14f); }
                        break;
                    }
                case "square":
                    {
                        int bar = (s / 3) % 8, beat = s % 3;
                        if (beat == 0) Tone(0, Midi(SQ_ROOTS[bar] - 12), 0.5, Wave.Tri, 0.12f);
                        else Tone(0, Midi(SQ_ROOTS[bar] + 4), 0.3, Wave.Saw, 0.035f, 0.01, 0, 1200);
                        if (beat == 0 || bar % 2 == 1) Tone(0, Midi(SQ_MEL[bar] + (beat == 2 ? 2 : 0)), 0.5, Wave.Saw, 0.05f, 0.01, 0, 1500, 6);
                        break;
                    }
                case "desk":
                    {
                        int[] ch = DESKC[(s / 8) % 4];
                        if (s % 8 == 0) for (int k = 0; k < 4; k++) Tone(k * 0.02, Midi(ch[k]), 2.6, Wave.Sine, 0.05f, 0.08);
                        if (s % 2 == 0) Noise(0, 0.03, 8000, 0.7, 0.05f, FType.High);
                        if (s % 8 == 0 || s % 8 == 5) Tone(0, 110, 0.16, Wave.Sine, 0.18f, 0.01, 0, 0, 0, 50);
                        if (layerPulse && s % 2 == 0) Tone(0, Midi(ch[0] - 24), 0.3, Wave.Tri, 0.1f);
                        if (layerTick) Tone(0, 1800, 0.03, Wave.Sine, 0.04f);
                        break;
                    }
                case "pharmacy":
                    {
                        int n = PH_MEL[s % 16];
                        if (n != 0) Tone(0, Midi(n), 0.18, Wave.Square, 0.025f, 0.01, 0, 2400);
                        if (s % 4 == 0) Tone(0, Midi(48 + PH_B[(s / 8) % 4]), 0.3, Wave.Tri, 0.05f);
                        break;
                    }
                case "care":
                    {
                        int bar = (s / 3) % 8, beat = s % 3;
                        if (beat == 0) { Tone(0, Midi(CARE_R[bar] - 12), 2.0, Wave.Saw, 0.05f, 0.3, 0, 900); Tone(0, Midi(CARE_R[bar] + 16), 2.0, Wave.Saw, 0.03f, 0.4, 0, 1400); }
                        break;
                    }
                case "alex":
                    if (s == 0) { Tone(0, 55, 4.2, Wave.Sine, 0.12f, 0.5); Tone(0, 82.4, 4.2, Wave.Sine, 0.05f, 0.6); }
                    if (rng.NextDouble() < 0.6) Noise(0, 0.18, 500 + rng.NextDouble() * 500, 6, 0.08f);
                    break;
                case "daniel":
                    if (s % 2 == 0) Noise(0, 0.02, 3000, 3, 0.12f);
                    if (s == 3) Noise(0, 0.3, 5000, 1, 0.04f, FType.High);
                    break;
            }
        }

        void PlaySfx(string name)
        {
            if (!on) return;
            switch (name)
            {
                case "stamp": Tone(0, 90, 0.22, Wave.Sine, 0.6f, 0.01, 1, 0, 0, 40); Noise(0, 0.04, 1200, 0.8, 0.4f); break;
                case "chime": Tone(0, 1046.5, 0.9, Wave.Sine, 0.18f, 0.01, 1); Tone(0.09, 1568, 1.1, Wave.Sine, 0.14f, 0.01, 1); break;
                case "wrong": Tone(0, 196, 0.25, Wave.Square, 0.05f, 0.01, 1, 900); break;
                case "page": Noise(0, 0.22, 4000, 0.6, 0.18f); break;
                case "click": Tone(0, 900, 0.05, Wave.Sine, 0.08f, 0.01, 1); break;
                case "cuff": for (int i = 0; i < 4; i++) Noise(i * 0.22, 0.12, 280, 1.2, 0.5f, FType.Low); break;
                case "buzz": for (int i = 0; i < 2; i++) Tone(i * 0.3, 150, 0.2, Wave.Square, 0.05f, 0.01, 1, 400); break;
                case "coin": Tone(0, 1318, 0.12, Wave.Square, 0.05f, 0.01, 1, 3000); Tone(0.08, 1760, 0.25, Wave.Square, 0.05f, 0.01, 1, 3000); break;
                case "door": Noise(0, 0.25, 300, 0.7, 0.4f, FType.Low); Tone(0.05, 70, 0.2, Wave.Sine, 0.3f, 0.01, 1); break;
                case "purr": for (int i = 0; i < 30; i++) Noise(i * 0.045, 0.035, 180, 1, 0.25f, FType.Low); break;
                case "bell": { double[] p = { 0.5, 1, 1.183, 1.506, 2, 2.514, 3.011 }; for (int i = 0; i < p.Length; i++) Tone(0, 330 * p[i], 3.5 - i * 0.35, Wave.Sine, 0.07f / (1 + i * 0.4f), 0.01, 1); break; }
                case "swipe": { int[] ms = { 72, 76, 79, 83, 79 }; int m = ms[rng.Next(ms.Length)]; for (int k = 0; k < 3; k++) Tone(k * 0.11, Midi(m + k * 4), 0.12, Wave.Square, 0.035f, 0.01, 1, 2600); break; }
                case "good": { int[] n = { 60, 64, 67, 72 }; for (int k = 0; k < 4; k++) Tone(k * 0.12, Midi(n[k]), 1.2, Wave.Tri, 0.12f, 0.01, 1); break; }
                case "bad": { int[] n = { 57, 60, 64 }; for (int k = 0; k < 3; k++) Tone(k * 0.16, Midi(n[k] - 12), 1.2, Wave.Sine, 0.12f, 0.01, 1); break; }
                case "step": Noise(0, 0.03, 700, 2, 0.05f); break;
                case "pop": Tone(0, 660, 0.08, Wave.Sine, 0.12f, 0.005, 1, 0, 0, 990); break;
                case "pen": for (int i = 0; i < 6; i++) Noise(i * 0.05, 0.04, 2500 + i * 200, 2, 0.06f); break;
                case "thunder": Noise(0, 2.6, 90, 0.6, 0.5f, FType.Low); Noise(0.15, 1.8, 160, 0.8, 0.25f, FType.Low); break;
            }
        }

        // ---------- the audio callback ----------
        void OnAudioFilterRead(float[] data, int channels)
        {
            if (channels <= 0) return;
            local.Clear();
            string newTrack = null;
            lock (lk)
            {
                if (sfxQ.Count > 0) { local.AddRange(sfxQ); sfxQ.Clear(); }
                if (trackDirty) { newTrack = wantTrack; trackDirty = false; }
            }
            if (newTrack != null && newTrack != track) { track = newTrack; step = 0; nextStep = now + sr / 10; }
            for (int i = 0; i < local.Count; i++) PlaySfx(local[i]);

            int frames = data.Length / channels;
            float mTarget = on ? 0.9f : 0f;
            float rlT = rainLevelT, rcT = rainCutT;
            for (int f = 0; f < frames; f++)
            {
                if (track != "none" && now >= nextStep)
                {
                    try { if (on) Play(track, step); } catch (Exception) { }
                    int len = Len(track); step = (step + 1) % Math.Max(1, len);
                    nextStep += (long)(Spb(track) * sr);
                    if (nextStep < now) nextStep = now;
                }
                float mus = 0f, sfx = 0f;
                for (int vi = 0; vi < voices.Length; vi++)
                {
                    Voice v = voices[vi];
                    if (!v.active) continue;
                    if (v.delay > 0) { v.delay--; continue; }
                    float s;
                    if (v.wave == Wave.Noise)
                    {
                        s = ((float)rng.NextDouble() * 2f - 1f) * (1f - (float)v.t / v.nlen) * v.gain;
                    }
                    else
                    {
                        double p = v.phase; float o;
                        switch (v.wave)
                        {
                            case Wave.Sine: { double x = p * 1024.0; int ix = (int)x; float fr = (float)(x - ix); o = SIN[ix] + (SIN[ix + 1] - SIN[ix]) * fr; break; }
                            case Wave.Tri: o = (float)(4.0 * Math.Abs(p - 0.5) - 1.0); break;
                            case Wave.Square: o = p < 0.5 ? 1f : -1f; break;
                            default: o = (float)(2.0 * p - 1.0); break;
                        }
                        v.phase += v.freq / sr; if (v.phase >= 1.0) v.phase -= Math.Floor(v.phase);
                        v.freq *= v.glideK;
                        if (v.t < v.att) v.env *= v.kA; else v.env *= v.kD;
                        s = o * v.env;
                    }
                    if (v.ft != FType.None)
                    {
                        float y = v.b0 * s + v.b1 * v.x1 + v.b2 * v.x2 - v.a1 * v.y1 - v.a2 * v.y2;
                        v.x2 = v.x1; v.x1 = s; v.y2 = v.y1; v.y1 = y; s = y;
                    }
                    if (v.bus == 0) mus += s; else sfx += s;
                    v.t++;
                    if (v.t >= v.dur + 32) v.active = false;
                }
                // rain: looping noise through two one-pole low-passes
                rainLevel += (rlT - rainLevel) * 0.00006f;
                rainCut += (rcT - rainCut) * 0.0001f;
                rainK = 1f - (float)Math.Exp(-2.0 * Math.PI * rainCut / sr);
                float n = (float)rng.NextDouble() * 2f - 1f;
                rl1 += (n - rl1) * rainK; rl2 += (rl1 - rl2) * rainK;
                float rainS = rl2 * rainLevel * 1.6f;
                // small Schroeder reverb on music and effects
                float rin = (mus * 0.6f + sfx * 0.25f) * 0.12f, wet = 0f;
                for (int c = 0; c < 4; c++)
                {
                    float[] buf = comb[c]; int bi = combI[c]; float y = buf[bi];
                    combLp[c] = y * 0.7f + combLp[c] * 0.3f;
                    buf[bi] = rin + combLp[c] * 0.8f;
                    combI[c] = (bi + 1) % buf.Length; wet += y;
                }
                for (int a = 0; a < 2; a++)
                {
                    float[] buf = ap[a]; int bi = apI[a]; float bo = buf[bi];
                    float y = -wet + bo; buf[bi] = wet + bo * 0.5f; apI[a] = (bi + 1) % buf.Length; wet = y;
                }
                master += (mTarget - master) * 0.0005f;
                float outS = master * (mus * 0.42f + sfx * 0.7f + rainS * 0.5f + wet * 0.35f);
                outS = outS * (27f + outS * outS) / (27f + 9f * outS * outS);   // soft clip
                if (outS > 1f) outS = 1f; else if (outS < -1f) outS = -1f;
                int o2 = f * channels;
                for (int ch = 0; ch < channels; ch++) data[o2 + ch] += outS;
                now++;
            }
        }
    }
}
