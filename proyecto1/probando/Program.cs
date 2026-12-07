using System.Text.Json;

const string appSettingsPath = "appsettings.json";

if (!File.Exists(appSettingsPath))
{
    Console.WriteLine("No se encontro el archivo appsettings.json.");
    return;
}

using var appSettings = JsonDocument.Parse(File.ReadAllText(appSettingsPath));

var connectionString = appSettings.RootElement
    .GetProperty("ConnectionStrings")
    .GetProperty("DefaultConnection")
    .GetString();

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("La cadena de conexion no esta configurada.");
    return;
}

Console.WriteLine("Iniciando simulacion de conexion...");
Console.WriteLine($"Cadena de conexion: {connectionString}");
Console.WriteLine("Estado: conexion simulada exitosa.");
