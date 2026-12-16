using System.Collections.Generic;
using UnityEngine;

// The scene supplies no UI dependencies. Draw on Repaint only so IMGUI layout,
// input and paint passes cannot advance the game multiple times per frame.
public sealed class Rumble : MonoBehaviour, ITable
{
    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, AudioClip> cues = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, Color> colors = new Dictionary<string, Color>();
    Book book;
    AudioSource music, effects;
    GUIStyle label;
    string pressed = "";
    bool released;
    Vector2 pointer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!FindObjectOfType<Rumble>()) new GameObject("Tummy Rumble").AddComponent<Rumble>();
    }

    void Awake()
    {
        if (!Camera.main)
        {
            var cam = gameObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Paint("#272939");
        }
        if (!FindObjectOfType<AudioListener>()) gameObject.AddComponent<AudioListener>();
        music = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("Crayons");
        music.loop = true;
        book = new Book(this);
        music.Play();
    }

    Color Paint(string hex)
    {
        if (!colors.TryGetValue(hex, out Color value))
        {
            ColorUtility.TryParseHtmlString(hex, out value);
            colors.Add(hex, value);
        }
        return value;
    }

    void OnGUI()
    {
        float scale = Mathf.Min(Screen.width / 1440f, Screen.height / 810f);
        if (scale <= 0) return;
        Vector2 offset = new Vector2((Screen.width - 1440 * scale) / 2, (Screen.height - 810 * scale) / 2);
        var e = Event.current;
        if (!released) pointer = (e.mousePosition - offset) / scale;
        if (e.type == EventType.MouseUp && e.button == 0) released = true;
        if (e.type == EventType.KeyDown)
        {
            switch (e.keyCode)
            {
                case KeyCode.Escape: pressed = "Escape"; break;
                case KeyCode.Return: pressed = "Enter"; break;
                case KeyCode.R: pressed = "r"; break;
                default:
                    if (e.character >= '1' && e.character <= '4') pressed = e.character.ToString();
                    break;
            }
        }
        if (e.type != EventType.Repaint) return;
        if (label == null) label = new GUIStyle(GUI.skin.label) {
            font = Resources.Load<Font>("PatrickHand"), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            wordWrap = false, padding = new RectOffset(), richText = false
        };
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
        book.Frame(Time.unscaledDeltaTime, pointer.x, pointer.y, released, pressed);
        GUI.matrix = previous;
        released = false;
        pressed = "";
    }

    public void Image(string name, float x, float y, float w, float h, int columns,
        int rows, int frame, bool flip, float alpha, float rotation)
    {
        if (!textures.TryGetValue(name, out Texture2D texture))
        {
            texture = Resources.Load<Texture2D>("Crayon/" + name);
            textures.Add(name, texture);
        }
        if (!texture) return;
        var target = new Rect(x, y, w, h);
        var uv = new Rect((frame % columns + (flip ? 1 : 0)) / (float)columns,
            1f - (frame / columns + 1f) / rows, (flip ? -1f : 1f) / columns, 1f / rows);
        Matrix4x4 previous = GUI.matrix;
        if (rotation != 0) GUIUtility.RotateAroundPivot(rotation, target.center);
        GUI.color = new Color(1, 1, 1, alpha);
        GUI.DrawTextureWithTexCoords(target, texture, uv);
        GUI.color = Color.white;
        GUI.matrix = previous;
    }

    public void Label(string value, float x, float y, float w, float h, int size, string color)
    {
        label.normal.textColor = Paint(color);
        size = Mathf.RoundToInt(size * 1.2f);
        label.fontSize = size;
        var content = new GUIContent(value);
        Vector2 measured = label.CalcSize(content);
        if (measured.x > w || measured.y > h)
            label.fontSize = Mathf.Max(1, Mathf.FloorToInt(size * Mathf.Min(w / measured.x, h / measured.y)));
        GUI.Label(new Rect(x, y, w, h), content, label);
    }

    public void Box(float x, float y, float w, float h, string color, float alpha)
    {
        Color tint = Paint(color);
        tint.a = alpha;
        GUI.color = tint;
        GUI.DrawTexture(new Rect(x,y,w,h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    public void Music(float volume) => music.volume = volume;
    public void Sound(string name, float volume, float pitch)
    {
        if (!cues.TryGetValue(name, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>(name);
            cues.Add(name, clip);
        }
        effects.pitch = pitch;
        if (clip) effects.PlayOneShot(clip, volume);
    }
    public string Get(string key) => PlayerPrefs.GetString(key);
    public void Set(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }
    public string Encode(Run value) => JsonUtility.ToJson(value);
    public Run Decode(string json) => JsonUtility.FromJson<Run>(json);
    public void Fullscreen() => Screen.fullScreen = !Screen.fullScreen;
}
