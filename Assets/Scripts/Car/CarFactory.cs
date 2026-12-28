using UnityEngine;
public static class CarFactory {
    public static readonly Color[] Colors = { Color.red, new Color(0, .35f, 1), Color.yellow, Color.black, Color.white, new Color(0, .7f, .3f) };
    public static CarController Create(Transform parent, int model, int color, Vector3 pos, Quaternion rot) {
        var root = new GameObject(Save.Names[model]);
        root.transform.SetParent(parent); root.transform.SetPositionAndRotation(pos, rot);
        var rb = root.AddComponent<Rigidbody>(); rb.mass = 1300; rb.interpolation = RigidbodyInterpolation.Interpolate;
        var box = root.AddComponent<BoxCollider>(); box.center = new Vector3(0, .8f, 0); box.size = new Vector3(1.9f, .6f, 4.2f);
        var t = root.transform; var paint = Colors[color]; var glass = new Color(.05f, .1f, .15f);
        Part(t, new Vector3(0, .72f, 0), new Vector3(1.9f, .42f, 4.2f), paint);
        Part(t, new Vector3(0, 1.1f, -.35f), new Vector3(1.5f, .4f, 1.8f - model * .15f), glass);
        Part(t, new Vector3(0, 1.33f, -.45f), new Vector3(1.45f, .08f, 1.1f), paint);
        Part(t, new Vector3(0, 1.1f + model * .08f, -1.95f), new Vector3(1.9f, .08f, .4f), paint);
        foreach (float x in new[] { -.6f, .6f }) {
            Part(t, new Vector3(x, .76f, 2.11f), new Vector3(.45f, .12f, .03f), Color.white);
            Part(t, new Vector3(x, .76f, -2.11f), new Vector3(.45f, .12f, .03f), Color.red);
        }
        var car = root.AddComponent<CarController>(); car.rb = rb;
        car.wheels = new WheelCollider[4]; car.meshes = new Transform[4];
        for (int i = 0; i < 4; i++) {
            var w = new GameObject("WheelCollider" + i).AddComponent<WheelCollider>();
            w.transform.SetParent(t, false);
            w.transform.localPosition = new Vector3(i % 2 == 0 ? -.95f : .95f, .5f, i < 2 ? 1.4f : -1.4f);
            w.radius = .4f; w.mass = 25; w.suspensionDistance = .2f;
            w.suspensionSpring = new JointSpring { spring = 40000, damper = 4500, targetPosition = .5f };
            var f = w.forwardFriction; f.stiffness = 1.8f; w.forwardFriction = f;
            var pivot = new GameObject("WheelMesh" + i).transform; pivot.SetParent(t, false);
            var tire = Part(pivot, Vector3.zero, new Vector3(.8f, .17f, .8f), new Color(.04f, .04f, .04f), PrimitiveType.Cylinder);
            tire.localRotation = Quaternion.Euler(0, 0, 90);
            Part(pivot, Vector3.zero, new Vector3(.38f, .5f, .09f), Color.gray);
            car.wheels[i] = w; car.meshes[i] = pivot;
        }
        rb.centerOfMass = new Vector3(0, .35f, 0);
        return car;
    }
    public static Transform Part(Transform parent, Vector3 pos, Vector3 scale, Color c, PrimitiveType type = PrimitiveType.Cube, bool solid = false) {
        var g = GameObject.CreatePrimitive(type);
        if (!solid) { var col = g.GetComponent<Collider>(); col.enabled = false; Object.Destroy(col); }
        g.transform.SetParent(parent, false); g.transform.localPosition = pos; g.transform.localScale = scale;
        var m = g.GetComponent<Renderer>().material; m.color = c;
        m.SetFloat("_Metallic", .4f); m.SetFloat("_Glossiness", .65f);
        return g.transform;
    }
}
