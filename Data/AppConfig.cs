using System.Text.Json;

namespace NotasEscolares.Data;

public static class AppConfig
{
    private const string Defecto =
        "Server=localhost;Database=NotasEscolaresDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string ConnectionString { get; } = Leer();

    private static string Leer()
    {
        try
        {
            var ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(ruta))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(ruta));
                if (doc.RootElement.TryGetProperty("ConnectionString", out var cs) &&
                    !string.IsNullOrWhiteSpace(cs.GetString()))
                    return cs.GetString();
            }
        }
        catch { /* se usa la cadena por defecto */ }
        return Defecto;
    }
}
