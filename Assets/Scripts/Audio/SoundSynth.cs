using UnityEngine;
public class SoundSynth : MonoBehaviour {
    public static SoundSynth I; public CarController car;
    AudioSource engine, skid, music, fx; AudioClip shift, crash, beep, win; int gear = 1;
    delegate float Wave(float t);
    static AudioClip Clip(float len, Wave f) {
        var d = new float[(int)(44100 * len)];
        for (int i = 0; i < d.Length; i++) d[i] = f(i / 44100f);
        var c = AudioClip.Create("s", d.Length, 1, 44100, false); c.SetData(d, 0); return c;
    }
    AudioSource Loop(AudioClip c, float v) { var s = gameObject.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.volume = v; s.Play(); return s; }
    void Awake() {
        I = this;
        engine = Loop(Clip(1, t => ((t * 70) % 1 - .5f) * .6f + Mathf.Sin(t * 35 * 6.283f) * .3f), 0);
        skid = Loop(Clip(1, t => Random.Range(-.3f, .3f) + Mathf.Sin(t * 900 * 6.283f) * .2f), 0);
        float[] notes = { 110, 110, 165, 131, 147, 147, 220, 196 };
        music = Loop(Clip(3.2f, t => Mathf.Sign(Mathf.Sin(t * notes[(int)(t / .4f) % 8] * 6.283f)) * .15f * (1 - (t % .2f) * 4)), .4f);
        fx = gameObject.AddComponent<AudioSource>();
        shift = Clip(.08f, t => Random.Range(-.4f, .4f) * (1 - t / .08f));
        crash = Clip(.5f, t => Random.Range(-1f, 1f) * Mathf.Exp(-t * 9));
        beep = Clip(.2f, t => Mathf.Sin(t * 880 * 6.283f) * .5f);
        win = Clip(1.2f, t => Mathf.Sin(t * new float[] { 523, 659, 784, 1047 }[Mathf.Min(3, (int)(t / .25f))] * 6.283f) * .5f);
    }
    public void Crash() => fx.PlayOneShot(crash, .6f);
    public void Beep() => fx.PlayOneShot(beep);
    public void Win() => fx.PlayOneShot(win);
    void Update() {
        bool on = car && car.isActiveAndEnabled;
        engine.volume = on ? .3f : 0;
        skid.volume = on && (car.drifting || (car.braking && car.Kmh > 20)) ? .35f : 0;
        if (!on) return;
        engine.pitch = .5f + car.rpm / 4000;
        if (car.gear != gear) { fx.PlayOneShot(shift); gear = car.gear; }
    }
}
