using System.Text.Json;

namespace SportProkat.Models;

public class AppSettings
{
    public string Server { get; set; } = "127.0.0.1";
    public uint Port { get; set; } = 3306;
    public string Database { get; set; } = "SportProkat";
    public string ReaderLogin { get; set; } = "app_reader";
    public string ReaderPassword { get; set; } = "";
    public string RegisterLogin { get; set; } = "app_register";
    public string RegisterPassword { get; set; } = "";
    public string PickupAddress { get; set; } = "Адрес пункта проката не указан";
    public int WindowWidth { get; set; } = 1200;
    public int WindowHeight { get; set; } = 800;
    public int WindowLeft { get; set; } = -1;
    public int WindowTop { get; set; } = -1;
    public bool Maximized
    {
        get; set;
    }
    public bool RememberLogin { get; set; } = true;
    public string LastLogin { get; set; } = "";
    public string Feedback { get; set; } = "";
    private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SportProkat", "settings.json");
    public static AppSettings Load()
    {
        if (!File.Exists(FilePath))
            return new();
        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch (JsonException) { return new(); }
        catch (IOException) { return new(); }
    }
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
