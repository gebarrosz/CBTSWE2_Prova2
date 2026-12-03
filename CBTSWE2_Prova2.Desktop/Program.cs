// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Ponto de entrada da aplicação Desktop WinForms.
// ============================================================================

using CBTSWE2_Prova2.Desktop.Forms;
using CBTSWE2_Prova2.Desktop.Services;

namespace CBTSWE2_Prova2.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var config = DesktopConfig.Load();
        using var apiService = new ApiService(config.ApiBaseUrl);

        Application.Run(new FormLogin(apiService));
    }
}
