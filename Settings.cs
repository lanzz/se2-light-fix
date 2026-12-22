using System.Text.Json;
using SE2Core;

namespace SE2LightFix;

/// <summary>
/// settings.json next to the plugin DLL, created with defaults on first run and re-read whenever it
/// changes, so values can be tuned while the game runs.
/// </summary>
internal static class Settings
{
    private const float DefaultMinPointLightRange = 1f;
    private const string DefaultFile = "{\n  \"minPointLightRange\": 1.0\n}\n";

    private static volatile float _minPointLightRange = DefaultMinPointLightRange;
    private static string? _path;
    private static DateTime _loadedStamp;
    private static bool _triedCreate;

    /// <summary>
    /// Lowest point light range the renderer may use, as a fraction of each light's normal range
    /// (1 = always full range, 0 = leave the game's governor alone). Lower values give the GPU some
    /// of the headroom back in scenes with very many point lights.
    /// </summary>
    public static float MinPointLightRange => _minPointLightRange;

    public static void ReloadIfChanged()
    {
        _path ??= Path.Combine(Path.GetDirectoryName(typeof(Settings).Assembly.Location) ?? ".", "settings.json");

        if (!File.Exists(_path))
        {
            if (!_triedCreate)
            {
                _triedCreate = true;
                try { File.WriteAllText(_path, DefaultFile); }
                catch (Exception ex) { Log.Write($"Could not create settings.json: {ex.Message}"); }
            }
            return;
        }

        DateTime stamp;
        try { stamp = File.GetLastWriteTimeUtc(_path); }
        catch { return; }
        if (stamp == _loadedStamp)
            return;
        _loadedStamp = stamp;

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(_path));
            float value = json.RootElement.TryGetProperty("minPointLightRange", out var v) ? v.GetSingle() : DefaultMinPointLightRange;
            _minPointLightRange = Math.Clamp(value, 0f, 1f);
            Log.Write($"settings.json: minPointLightRange = {_minPointLightRange:0.##}");
        }
        catch (Exception ex)
        {
            Log.Write($"settings.json could not be read ({ex.Message}); keeping minPointLightRange = {_minPointLightRange:0.##}");
        }
    }
}
