using UnityEngine;
public enum State { Menu, Garage, Settings, Help, Race, Pause }
public class Game : MonoBehaviour {
    public static Game I;
    public State state = State.Menu;
    public RaceManager race;
    public FollowCamera cam;
    public Transform world;
    public int difficulty = 1, laps = 3;
    public bool night;
    Light sun; CarController showCar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { new GameObject("Game").AddComponent<Game>(); }

    void Awake() {
        I = this;
        if (Camera.main) Destroy(Camera.main.gameObject);
        var l = GameObject.Find("Directional Light"); if (l) Destroy(l);
        var c = new GameObject("MainCamera") { tag = "MainCamera" };
        c.AddComponent<Camera>().farClipPlane = 900; c.AddComponent<AudioListener>();
        cam = c.AddComponent<FollowCamera>();
        sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(45, -35, 0);
        difficulty = PlayerPrefs.GetInt("diff", 1); night = PlayerPrefs.GetInt("night", 0) == 1;
        laps = PlayerPrefs.GetInt("laps", 3);
        AudioListener.volume = PlayerPrefs.GetFloat("vol", .7f);
        gameObject.AddComponent<SoundSynth>(); gameObject.AddComponent<Menu>(); gameObject.AddComponent<HUD>();
        ShowMenu();
    }
    void Build() {
        Time.timeScale = 1; AudioListener.pause = false;
        if (world) { world.gameObject.SetActive(false); Destroy(world.gameObject); }
        world = new GameObject("World").transform; race = null;
        Track.Build(world, night);
        sun.intensity = night ? .15f : 1.1f;
        sun.color = night ? new Color(.5f, .6f, 1) : new Color(1, .95f, .85f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = night ? new Color(.18f, .2f, .3f) : new Color(.55f, .58f, .65f);
        cam.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        cam.GetComponent<Camera>().backgroundColor = night ? new Color(.02f, .03f, .09f) : new Color(.5f, .7f, .95f);
    }
    public void ShowMenu() { Build(); state = State.Menu; ShowCar(); }
    public void ShowCar() {
        if (showCar) { showCar.gameObject.SetActive(false); Destroy(showCar.gameObject); }
        showCar = CarFactory.Create(world, Save.Car, Save.ColorIndex, Track.Points[0] + Vector3.up * .3f, Track.Facing(0));
        cam.Orbit(showCar.transform);
    }
    public void StartRace() {
        Build();
        race = world.gameObject.AddComponent<RaceManager>();
        state = State.Race;
    }
    public void Pause(bool p) {
        state = p ? State.Pause : State.Race;
        Time.timeScale = p ? 0 : 1; AudioListener.pause = p;
    }
    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape) && race) Pause(state != State.Pause);
    }
}
