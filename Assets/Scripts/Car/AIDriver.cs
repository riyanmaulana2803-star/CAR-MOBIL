using UnityEngine;
public class AIDriver : MonoBehaviour {
    public RaceManager race; public Racer me; public float lane;
    float stuck;
    void FixedUpdate() {
        var c = me.car; int n = Track.Points.Length;
        int i = (me.passed + 2) % n;
        Vector3 target = Track.Points[i] + Track.Facing(i) * Vector3.right * lane;
        Vector3 local = transform.InverseTransformPoint(target);
        c.steer = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg / 25, -1, 1);
        float curve = Quaternion.Angle(Track.Facing(i), Track.Facing((i + 3) % n));
        int d = Game.I.difficulty;
        float want = Mathf.Max(55, (130 + d * 35) - curve * (2.2f - d * .4f));
        c.throttle = c.Kmh < want ? 1 : (c.Kmh > want + 15 ? -1 : 0);
        c.boost = d == 2 && curve < 8;
        stuck = !c.locked && c.Kmh < 5 ? stuck + Time.fixedDeltaTime : 0;
        if (stuck > 3) { race.Respawn(me); stuck = 0; }
    }
}
