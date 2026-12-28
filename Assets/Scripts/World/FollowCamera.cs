using UnityEngine;
public class FollowCamera : MonoBehaviour {
    Transform target; CarController car; bool orbit;
    public void Orbit(Transform t) { target = t; orbit = true; car = null; }
    public void Follow(CarController c) { car = c; target = c.transform; orbit = false; transform.position = target.position - target.forward * 8 + Vector3.up * 3; }
    void LateUpdate() {
        if (!target) return;
        Vector3 want;
        if (orbit) {
            float a = Time.unscaledTime * .4f;
            want = target.position + new Vector3(Mathf.Sin(a) * 7, 2.5f, Mathf.Cos(a) * 7);
            transform.position = want;
        } else {
            want = target.position - target.forward * 7.5f + Vector3.up * 3;
            transform.position = Vector3.Lerp(transform.position, want, 1 - Mathf.Exp(-8 * Time.deltaTime));
        }
        transform.LookAt(target.position + Vector3.up);
        GetComponent<Camera>().fieldOfView = 60 + (car ? Mathf.Clamp(car.Kmh / 12, 0, 22) : 0);
    }
}
