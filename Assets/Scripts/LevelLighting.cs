using UnityEngine;
using UnityEngine.Rendering;

// one row per scene: sun colour + intensity, ambient colour and fog.
// row 0 is the menu (also used for credits). the scripts, player and HUD are the
// same in every level, only this row changes, so each level feels like its own place.
// it runs in Awake so the right light is there before the first frame is drawn.
public class LevelLighting : MonoBehaviour
{
    [System.Serializable]
    public struct LevelLook
    {
        public string mood;
        public Color sun;
        public float intensity;
        public Color ambient;
        public Color fog;
        public float fogDensity; // exponential squared, 0 means no fog at all

        public LevelLook(string mood, string sun, float intensity, string ambient, string fog, float fogDensity)
        {
            this.mood = mood;
            this.sun = Hex(sun);
            this.intensity = intensity;
            this.ambient = Hex(ambient);
            this.fog = Hex(fog);
            this.fogDensity = fogDensity;
        }
    }

    // the whole lighting plan in one place. reasons for every number are in the README
    public static readonly LevelLook[] Looks =
    {
        new LevelLook("lights on",   "#FFFFFF", 0.60f, "#4A5568", "#4A5568", 0.000f), // 0 menu
        new LevelLook("morning",     "#FFE4C0", 1.10f, "#7088A8", "#A4B4C8", 0.000f), // 1
        new LevelLook("golden hour", "#FFB870", 0.90f, "#5C6A8A", "#C4B49A", 0.006f), // 2
        new LevelLook("campfire",    "#46587A", 0.28f, "#222B42", "#0D121B", 0.012f), // 3
        new LevelLook("ice cavern",  "#BCE4FF", 0.55f, "#3C5A78", "#15314A", 0.020f), // 4
        new LevelLook("storm",       "#C6CDDA", 0.50f, "#535E6C", "#394049", 0.030f), // 5
    };

    public Light sun;
    public bool tintCameraBackground = true; // levels only, the menu camera is covered by UI anyway

    // the intro reads this so the sun rises to the right brightness
    public float TargetIntensity { get; private set; }

    void Awake()
    {
        int index = gameObject.scene.buildIndex;
        if (index < 0 || index >= Looks.Length) index = 0; // credits use the menu row
        Apply(Looks[index], sun);
        TargetIntensity = Looks[index].intensity;

        if (tintCameraBackground && Camera.main != null)
            Camera.main.backgroundColor = Looks[index].fog; // so the edge of the maze melts into the fog
    }

    // static so the same values can also be put into the scene itself before baking
    public static void Apply(LevelLook look, Light sun)
    {
        // Flat first! with the default Skybox source the ambient colour gets ignored
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun != null)
        {
            sun.color = look.sun;
            sun.intensity = look.intensity;
        }
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
