using Supabase;

public class SupabaseService
{
    public Supabase.Client Client { get; private set; }

    public SupabaseService()
    {
        // Lê config JSON
        using var stream = FileSystem.OpenAppPackageFileAsync("supabase.json").Result;
        using var reader = new StreamReader(stream);
        var json = reader.ReadToEnd();
        var config = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);

        var url = config["url"];
        var key = config["anonKey"];

        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = false
        };

        Client = new Supabase.Client(url, key, options);
        Client.InitializeAsync().Wait();
    }
}
