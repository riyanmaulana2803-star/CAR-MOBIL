using UnityEngine;
public class CarController : MonoBehaviour {
    public WheelCollider[] wheels; public Transform[] meshes; // FL FR RL RR
    public float torque = 1500, topSpeed = 200, maxSteer = 30, grip = 1.6f;
    [HideInInspector] public float throttle, steer, nitro = 1, health = 100, rpm = 900;
    [HideInInspector] public bool handbrake, boost, locked, drifting, braking;
    public int gear = 1;
    public Rigidbody rb;
    ParticleSystem[] smoke;
    public Vector3 Velocity {
#if UNITY_6000_0_OR_NEWER
        get => rb.linearVelocity; set => rb.linearVelocity = value;
#else
        get => rb.velocity; set => rb.velocity = value;
#endif
    }
    public float Kmh => Velocity.magnitude * 3.6f;
    void Start() {
        smoke = new[] { Smoke(wheels[2]), Smoke(wheels[3]) };
    }
    ParticleSystem Smoke(WheelCollider w) {
        var go = new GameObject("Smoke"); go.transform.SetParent(w.transform, false);
        go.transform.localPosition = Vector3.down * .3f;
        var p = go.AddComponent<ParticleSystem>();
        var m = p.main; m.startLifetime = 1; m.startSpeed = .5f; m.startSize = 1.2f;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.startColor = new Color(.85f, .85f, .85f, .4f);
        var e = p.emission; e.rateOverTime = 0;
        go.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Sprites/Default"));
        return p;
    }
    void FixedUpdate() {
        float fwd = Vector3.Dot(Velocity, transform.forward) * 3.6f;
        float drive = locked ? 0 : throttle;
        braking = locked || (drive < 0 && fwd > 3) || (drive > 0 && fwd < -3);
        bool nos = boost && nitro > 0 && drive > 0 && !locked;
        nitro = Mathf.Clamp01(nitro + (nos ? -.35f : .06f) * Time.fixedDeltaTime);
        float limit = topSpeed * (nos ? 1.25f : 1) * Mathf.Lerp(.7f, 1, health / 100);
        float t = braking || Kmh > limit || (drive < 0 && fwd < -50) ? 0 : drive * torque * (nos ? 1.8f : 1);
        float s = steer * Mathf.Lerp(maxSteer, maxSteer * .35f, Kmh / 220);
        for (int i = 0; i < 4; i++) {
            var w = wheels[i];
            w.motorTorque = i > 1 ? t : t * .4f;
            w.steerAngle = i < 2 ? s : 0;
            w.brakeTorque = braking ? 3500 : (handbrake && i > 1 ? 5000 : 0);
            var side = w.sidewaysFriction; side.stiffness = handbrake && i > 1 ? grip * .45f : grip; w.sidewaysFriction = side;
        }
        rb.AddForce(-transform.up * Velocity.magnitude * 60);
    }
    void Update() {
        for (int i = 0; i < 4; i++) {
            wheels[i].GetWorldPose(out var p, out var q);
            meshes[i].SetPositionAndRotation(p, q);
        }
        drifting = wheels[2].GetGroundHit(out var hit) && Mathf.Abs(hit.sidewaysSlip) > .25f && Kmh > 30;
        foreach (var s in smoke) { var e = s.emission; e.rateOverTime = drifting ? 30 : 0; }
        float band = topSpeed / 6f;
        gear = Mathf.Clamp(1 + (int)(Kmh / band), 1, 6);
        rpm = Mathf.Lerp(rpm, 1800 + Mathf.Clamp01((Kmh - (gear - 1) * band) / band) * 6000, Time.deltaTime * 8);
    }
    void OnCollisionEnter(Collision c) {
        float v = c.relativeVelocity.magnitude;
        if (v < 5) return;
        health = Mathf.Max(0, health - v * .7f);
        SoundSynth.I.Crash();
    }
    public void ResetTo(Vector3 p, Quaternion r) {
        Velocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
        rb.position = p; rb.rotation = r; transform.SetPositionAndRotation(p, r);
    }
}
