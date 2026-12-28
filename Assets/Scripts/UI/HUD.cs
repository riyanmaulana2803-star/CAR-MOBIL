using UnityEngine;
public class HUD : MonoBehaviour {
    static void Bar(Rect r, float v, Color c) {
        GUI.Box(r, ""); GUI.color = c;
        GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
    void OnGUI() {
        var g = Game.I; var r = g.race;
        if (g.state != State.Race || !r || r.player == null || r.finished) return;
        float k = Screen.height / 720f, w = Screen.width / k;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
        var c = r.player.car;
        var s = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        int lap = Mathf.Min(g.laps, r.player.passed / Track.Points.Length + 1);
        GUI.Label(new Rect(20, 20, 400, 150), $"POSISI {r.Position()}/{r.racers.Count}\nLAP {lap}/{g.laps}\nWAKTU {r.time:0.00}", s);
        GUI.Label(new Rect(w - 280, 560, 280, 100), $"{c.Kmh:0} KM/H\nGEAR {(c.throttle < 0 && !c.braking ? "R" : c.gear.ToString())}   RPM {c.rpm:0}", s);
        Bar(new Rect(w - 280, 640, 250, 14), c.rpm / 8000, Color.red);
        Bar(new Rect(w - 280, 665, 250, 14), c.nitro, Color.cyan);
        GUI.Label(new Rect(20, 650, 120, 30), "BODI", s);
        Bar(new Rect(110, 660, 200, 14), c.health / 100, Color.green);
        var m = new Vector2(w - 120, 100);
        GUI.Box(new Rect(m.x - 105, m.y - 80, 210, 160), "");
        foreach (var p in Track.Points) Dot(m, p, 3, Color.gray);
        foreach (var x in r.racers) Dot(m, x.car.transform.position, x.isPlayer ? 9 : 6, x.isPlayer ? Color.yellow : Color.red);
        s.fontSize = 90; s.alignment = TextAnchor.MiddleCenter;
        if (r.countdown > 0) GUI.Label(new Rect(0, 200, w, 150), r.countdown > 1 ? ((int)r.countdown).ToString() : "GO!", s);
    }
    static void Dot(Vector2 m, Vector3 p, float size, Color c) {
        GUI.color = c;
        GUI.DrawTexture(new Rect(m.x + p.x * .45f - size / 2, m.y - p.z * .5f - size / 2, size, size), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
