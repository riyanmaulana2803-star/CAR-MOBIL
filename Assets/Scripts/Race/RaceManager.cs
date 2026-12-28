using System.Collections.Generic;
using UnityEngine;
public class Racer { public CarController car; public int passed; public bool isPlayer; }
public class RaceManager : MonoBehaviour {
    public List<Racer> racers = new List<Racer>();
    public Racer player;
    public float countdown = 3.99f, time;
    public bool finished; public int place, reward;
    void Start() {
        for (int i = 0; i < 5; i++) {
            bool isP = i == 4;
            int back = i / 2;
            Vector3 f = Track.Facing(0) * Vector3.forward, r = Track.Facing(0) * Vector3.right;
            var car = CarFactory.Create(transform, isP ? Save.Car : i % 3, isP ? Save.ColorIndex : (i + 1) % 6,
                Track.Points[0] - f * (5 + back * 6) + r * (i % 2 == 0 ? -3 : 3) + Vector3.up * .3f, Track.Facing(0));
            var x = new Racer { car = car, isPlayer = isP };
            car.locked = true; racers.Add(x);
            if (isP) {
                player = x;
                car.torque += Save.Car * 250 + Save.Level("engine") * 150;
                car.topSpeed += Save.Car * 15 + Save.Level("speed") * 10;
                car.grip += Save.Level("handling") * .15f;
                var p = car.gameObject.AddComponent<PlayerDriver>(); p.race = this; p.me = x;
                Game.I.cam.Follow(car);
                SoundSynth.I.car = car;
            } else {
                car.torque = 1300 + Game.I.difficulty * 300;
                var a = car.gameObject.AddComponent<AIDriver>(); a.race = this; a.me = x; a.lane = (i - 1.5f) * 2.5f;
            }
        }
    }
    void Update() {
        if (countdown > -1) {
            int before = Mathf.CeilToInt(countdown);
            countdown -= Time.deltaTime;
            if (countdown > 0 && Mathf.CeilToInt(countdown) != before) SoundSynth.I.Beep();
            if (countdown <= 1) foreach (var r in racers) r.car.locked = finished;
        }
        if (countdown <= 1 && !finished) time += Time.deltaTime;
        int n = Track.Points.Length;
        foreach (var r in racers) {
            Vector3 d = Track.Points[(r.passed + 1) % n] - r.car.transform.position; d.y = 0;
            if (countdown <= 1 && d.magnitude < 13) r.passed++;
            if (!finished && r.passed >= n * Game.I.laps) Finish(r);
        }
    }
    void Finish(Racer r) {
        if (!r.isPlayer) { r.car.locked = true; return; }
        place = Position(); finished = true;
        reward = new[] { 1500, 900, 600, 300, 150 }[place - 1] * (Game.I.difficulty + 1);
        Save.Coins += reward;
        r.car.locked = true;
        Game.I.cam.Orbit(r.car.transform);
        if (place == 1) SoundSynth.I.Win();
    }
    float Score(Racer r) => r.passed * 1000 - Vector3.Distance(r.car.transform.position, Track.Points[(r.passed + 1) % Track.Points.Length]);
    public int Position() {
        int p = 1; int goal = Track.Points.Length * Game.I.laps;
        foreach (var r in racers) if (r != player && (r.passed >= goal || Score(r) > Score(player))) p++;
        return p;
    }
    public void Respawn(Racer r) {
        int i = r.passed % Track.Points.Length;
        r.car.ResetTo(Track.Points[i] + Vector3.up * .5f, Track.Facing(i));
    }
}
