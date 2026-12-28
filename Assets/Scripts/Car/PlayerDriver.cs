using UnityEngine;
public class PlayerDriver : MonoBehaviour {
    public RaceManager race; public Racer me;
    void Update() {
        var c = me.car;
        c.throttle = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        c.steer = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        c.handbrake = Input.GetKey(KeyCode.Space);
        c.boost = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (Input.GetKeyDown(KeyCode.R) && !c.locked) race.Respawn(me);
    }
}
