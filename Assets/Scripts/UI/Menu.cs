using UnityEngine;
public class Menu : MonoBehaviour {
    static bool Btn(string s) => GUILayout.Button(s, GUILayout.Height(40));
    void OnGUI() {
        var g = Game.I;
        float k = Screen.height / 720f; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
        GUI.skin.button.fontSize = GUI.skin.label.fontSize = GUI.skin.box.fontSize = 20;
        if (g.state == State.Race) {
            if (g.race && g.race.finished) {
                GUILayout.BeginArea(new Rect(40, 180, 340, 300), GUI.skin.box);
                GUILayout.Label(g.race.place == 1 ? "KAMU MENANG!" : "KAMU KALAH - Posisi " + g.race.place);
                GUILayout.Label($"Waktu {g.race.time:0.00}s  |  +{g.race.reward} koin");
                if (Btn("RESTART")) g.StartRace();
                if (Btn("MENU UTAMA")) g.ShowMenu();
                GUILayout.EndArea();
            }
            return;
        }
        float slide = Mathf.SmoothStep(-380, 40, Time.unscaledTime);
        GUILayout.BeginArea(new Rect(slide, 40, 360, 650), GUI.skin.box);
        GUILayout.Label("ULTIMATE CAR RACING 3D");
        if (g.state == State.Menu) {
            if (Btn("PLAY GAME")) g.StartRace();
            if (Btn("GARAGE")) g.state = State.Garage;
            if (Btn("SETTINGS")) g.state = State.Settings;
            if (Btn("HOW TO PLAY")) g.state = State.Help;
            if (Btn("EXIT GAME")) Application.Quit();
        } else if (g.state == State.Pause) {
            if (Btn("RESUME")) g.Pause(false);
            if (Btn("RESTART")) g.StartRace();
            if (Btn("MENU UTAMA")) g.ShowMenu();
        } else {
            if (g.state == State.Garage) Garage();
            if (g.state == State.Settings) {
                if (Btn("Kesulitan: " + new[] { "Easy", "Medium", "Hard" }[g.difficulty])) PlayerPrefs.SetInt("diff", g.difficulty = (g.difficulty + 1) % 3);
                if (Btn("Lap: " + g.laps)) PlayerPrefs.SetInt("laps", g.laps = g.laps % 5 + 1);
                if (Btn("Waktu: " + (g.night ? "Malam" : "Siang"))) { g.night = !g.night; PlayerPrefs.SetInt("night", g.night ? 1 : 0); g.ShowMenu(); g.state = State.Settings; }
                GUILayout.Label("Volume");
                AudioListener.volume = GUILayout.HorizontalSlider(AudioListener.volume, 0, 1);
                PlayerPrefs.SetFloat("vol", AudioListener.volume);
            }
            if (g.state == State.Help) GUILayout.Label("W: Gas\nS: Rem / Mundur\nA / D: Belok\nSpace: Handbrake (drift)\nShift: Nitro\nR: Reset posisi\nEsc: Pause\n\nLewati semua checkpoint. Finis pertama untuk menang.");
            if (Btn("KEMBALI")) { PlayerPrefs.Save(); g.ShowMenu(); }
        }
        GUILayout.EndArea();
    }
    int view;
    void Garage() {
        GUILayout.Label("Koin: " + Save.Coins);
        for (int i = 0; i < 3; i++) {
            bool own = Save.Owns(i);
            if (Btn(Save.Names[i] + (own ? (Save.Car == i ? "  [DIPAKAI]" : "  (dimiliki)") : "  - " + Save.Prices[i] + " koin"))) {
                if (own || Save.Spend(Save.Prices[i])) { PlayerPrefs.SetInt("own" + i, 1); Save.Car = i; Game.I.ShowCar(); }
            }
        }
        if (Btn("Ganti Warna")) { Save.ColorIndex = (Save.ColorIndex + 1) % CarFactory.Colors.Length; Game.I.ShowCar(); }
        foreach (var kind in new[] { "engine", "speed", "handling" }) {
            int lv = Save.Level(kind), cost = 500 * (lv + 1);
            if (Btn($"Upgrade {kind} {lv}/3 " + (lv < 3 ? $"({cost})" : "MAX")) && lv < 3 && Save.Spend(cost))
                PlayerPrefs.SetInt(kind + Save.Car, lv + 1);
        }
        GUILayout.Label("Kamera berputar 360° otomatis.");
    }
}
