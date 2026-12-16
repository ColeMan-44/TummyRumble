using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Text.Json.Serialization;

[assembly: SupportedOSPlatform("browser")]

[JsonSerializable(typeof(Run))]
[JsonSourceGenerationOptions(IncludeFields = true, IgnoreReadOnlyProperties = true)]
internal partial class Saves : JsonSerializerContext { }

public sealed partial class Browser : ITable
{
    private static Book book;

    public static void Main() => book = new Book(new Browser());

    [JSExport]
    public static void Frame(float dt, float x, float y, bool click, string key)
        => book.Frame(dt, x, y, click, key);

    public string Encode(Run run) => JsonSerializer.Serialize(run, Saves.Default.Run);
    public Run Decode(string json) => JsonSerializer.Deserialize(json, Saves.Default.Run);

    public void Image(string name, float x, float y, float w, float h, int columns, int rows, int frame, bool flip, float alpha, float rotation)
        => Draw(name, x, y, w, h, columns, rows, frame, flip, alpha, rotation);
    public void Label(string value, float x, float y, float w, float h, int size, string color)
        => Text(value, x, y, w, h, size, color);
    public void Box(float x, float y, float w, float h, string color, float alpha)
        => Fill(x, y, w, h, color, alpha);
    public void Sound(string name, float volume, float pitch) => Play(name, volume, pitch);
    public void Music(float volume) => Volume(volume);
    public string Get(string key) => Read(key);
    public void Set(string key, string value) => Write(key, value);
    public void Fullscreen() => ToggleFullscreen();

    [JSImport("draw", "table")]
    private static partial void Draw(string name, float x, float y, float w, float h, int columns, int rows, int frame, bool flip, float alpha, float rotation);
    [JSImport("text", "table")]
    private static partial void Text(string value, float x, float y, float w, float h, int size, string color);
    [JSImport("fill", "table")]
    private static partial void Fill(float x, float y, float w, float h, string color, float alpha);
    [JSImport("play", "table")]
    private static partial void Play(string name, float volume, float pitch);
    [JSImport("volume", "table")]
    private static partial void Volume(float volume);
    [JSImport("read", "table")]
    private static partial string Read(string key);
    [JSImport("write", "table")]
    private static partial void Write(string key, string value);
    [JSImport("fullscreen", "table")]
    private static partial void ToggleFullscreen();
}
