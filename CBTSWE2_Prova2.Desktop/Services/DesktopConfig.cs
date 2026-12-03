// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Leitura da configuração da URL da API para o aplicativo Desktop.
// ============================================================================

using System.Text.Json;

namespace CBTSWE2_Prova2.Desktop.Services;

public sealed class DesktopConfig
{
    public const string DefaultApiBaseUrl = "https://localhost:7184/";

    public string ApiBaseUrl { get; set; } = DefaultApiBaseUrl;

    public static DesktopConfig Load()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
            {
                return new DesktopConfig();
            }

            var json = File.ReadAllText(path);
            var cfg = JsonSerializer.Deserialize<DesktopConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (cfg is null || string.IsNullOrWhiteSpace(cfg.ApiBaseUrl))
            {
                return new DesktopConfig();
            }

            if (!cfg.ApiBaseUrl.EndsWith('/'))
            {
                cfg.ApiBaseUrl += "/";
            }

            return cfg;
        }
        catch
        {
            return new DesktopConfig();
        }
    }
}
