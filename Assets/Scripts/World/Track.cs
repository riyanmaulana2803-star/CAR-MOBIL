using UnityEngine;
public static class Track {
    public static readonly Vector3[] Points = Make();
    static Vector3[] Make() {
        var p = new Vector3[72];
        for (int i = 0; i < p.Length; i++) {
            float a = i * Mathf.PI * 2 / p.Length, r = 1 + .18f * Mathf.Sin(3 * a);
            p[i] = new Vector3(Mathf.Cos(a) * 170 * r, 0, Mathf.Sin(a) * 120 * r);
        }
        return p;
    }
    public static Quaternion Facing(int i) => Quaternion.LookRotation(Points[(i + 1) % Points.Length] - Points[i]);
    static void Strip(Transform w, Vector3 a, Vector3 b, float y, float width, float height, Color c, bool solid) {
        var t = CarFactory.Part(w, (a + b) / 2 + Vector3.up * y, new Vector3(width, height, Vector3.Distance(a, b) + .6f), c, PrimitiveType.Cube, solid);
        t.localRotation = Quaternion.LookRotation(b - a);
    }
    public static void Build(Transform w, bool night) {
        int n = Points.Length;
        CarFactory.Part(w, Vector3.down * .5f, new Vector3(900, 1, 900), new Color(.18f, .35f, .15f), PrimitiveType.Cube, true);
        for (int i = 0; i < n; i++) {
            Vector3 a = Points[i], b = Points[(i + 1) % n];
            Vector3 ra = Facing(i) * Vector3.right, rb = Facing((i + 1) % n) * Vector3.right;
            Strip(w, a, b, .005f + (i % 2) * .002f, 18, .01f, new Color(.13f, .13f, .15f), false);
            Strip(w, a, b, .02f, .25f, .01f, Color.white, false);
            foreach (int s in new[] { -1, 1 })
                Strip(w, a + ra * 9.5f * s, b + rb * 9.5f * s, .6f, .5f, 1.2f, i % 2 == 0 ? Color.red : Color.white, true);
            Vector3 outer = a - ra * 16, side = a + ra * 16;
            Vector3 far = new Vector3(a.x, 0, a.z) * 1.28f, near = new Vector3(a.x, 0, a.z) * .72f;
            if (i % 3 == 0) { // gedung dan pohon
                float h = 12 + (i * 7) % 30;
                CarFactory.Part(w, far + Vector3.up * h / 2, new Vector3(10, h, 10), new Color(.35f, .42f, .55f));
                for (int f = 3; f < h; f += 4)
                    CarFactory.Part(w, far + Vector3.up * f, new Vector3(10.1f, 1, 10.1f), night ? Color.yellow : new Color(.6f, .8f, .9f));
            } else {
                CarFactory.Part(w, near + Vector3.up * 2, new Vector3(.8f, 2, .8f), new Color(.35f, .2f, .1f), PrimitiveType.Cylinder);
                CarFactory.Part(w, near + Vector3.up * 5, Vector3.one * 4.5f, new Color(.1f, .45f, .15f), PrimitiveType.Sphere);
            }
            if (i % 6 == 0) { // lampu jalan
                CarFactory.Part(w, side + Vector3.up * 4, new Vector3(.3f, 4, .3f), Color.gray, PrimitiveType.Cylinder);
                var lamp = CarFactory.Part(w, side + Vector3.up * 8, Vector3.one, new Color(1, .95f, .6f), PrimitiveType.Sphere);
                if (night) { var l = lamp.gameObject.AddComponent<Light>(); l.range = 30; l.intensity = 2; l.color = new Color(1, .85f, .6f); }
            }
            if (i < 4 || i > n - 4) // penonton
                for (int k = 0; k < 8; k++)
                    CarFactory.Part(w, outer - ra * (k % 2) * 2 + Facing(i) * Vector3.forward * k + Vector3.up * (1 + k % 2),
                        new Vector3(.7f, .9f, .7f), Color.HSVToRGB((k * .13f + i * .07f) % 1, .8f, 1), PrimitiveType.Capsule);
            if (i % 18 == 0) { // gerbang START/FINISH dan checkpoint
                var c = i == 0 ? Color.white : new Color(0, .8f, 1);
                foreach (int s in new[] { -1, 1 }) CarFactory.Part(w, a + ra * 10 * s + Vector3.up * 3.5f, new Vector3(.6f, 7, .6f), c);
                CarFactory.Part(w, a + Vector3.up * 7, new Vector3(20, 1, .5f), c).localRotation = Facing(i);
                if (i == 0) for (int k = 0; k < 18; k++)
                    CarFactory.Part(w, a + ra * (k - 8.5f) + Vector3.up * .03f, new Vector3(1, .01f, 2), k % 2 == 0 ? Color.white : Color.black).localRotation = Facing(0);
            }
        }
        for (int i = 0; i < 16; i++) { // pegunungan
            float a = i * Mathf.PI / 8;
            CarFactory.Part(w, new Vector3(Mathf.Cos(a) * 390, -10, Mathf.Sin(a) * 390), new Vector3(160, 80 + i % 3 * 30, 160), new Color(.25f, .3f, .32f), PrimitiveType.Sphere);
        }
    }
}
