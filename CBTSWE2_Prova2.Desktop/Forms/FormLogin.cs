// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Tela de autenticação (Login) da aplicação Desktop WinForms.
// ============================================================================

using CBTSWE2_Prova2.Desktop.Services;

namespace CBTSWE2_Prova2.Desktop.Forms;

public sealed class FormLogin : Form
{
    private readonly ApiService _apiService;

    private readonly TextBox _txtNome;
    private readonly TextBox _txtSenha;
    private readonly Button _btnEntrar;
    private readonly Label _lblMensagem;

    private static readonly Color Slate900 = Color.FromArgb(15, 23, 42);
    private static readonly Color Slate700 = Color.FromArgb(51, 65, 85);
    private static readonly Color Slate500 = Color.FromArgb(100, 116, 139);
    private static readonly Color Slate50 = Color.FromArgb(248, 250, 252);
    private static readonly Color Emerald600 = Color.FromArgb(5, 150, 105);
    private static readonly Color Emerald700 = Color.FromArgb(4, 120, 87);
    private static readonly Color Red600 = Color.FromArgb(220, 38, 38);

    public FormLogin(ApiService apiService)
    {
        _apiService = apiService;

        Text = "CBTSWE2 - Prova II | Login Desktop";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(440, 445);
        BackColor = Slate50;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // Cabeçalho
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Slate900,
            Padding = new Padding(24, 18, 24, 14)
        };

        var lblTitulo = new Label
        {
            Text = "Gestão de Usuários",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 18)
        };

        var lblSubtitulo = new Label
        {
            Text = "CBTSWE2 - Prova II • IFSP Campus Cubatão",
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(25, 54)
        };

        pnlHeader.Controls.Add(lblTitulo);
        pnlHeader.Controls.Add(lblSubtitulo);

        var pnlAccent = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = Emerald600
        };

        // Rodapé
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            BackColor = Color.White,
            Padding = new Padding(12, 8, 12, 8)
        };

        var lblAutores = new Label
        {
            Text = "Luiz Felipe Gonçalves da Silva • Geovanna Barros de Assunção",
            ForeColor = Slate500,
            Font = new Font("Segoe UI", 8.2F, FontStyle.Regular),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlFooter.Controls.Add(lblAutores);

        // Corpo
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 22, 30, 16),
            BackColor = Slate50
        };

        var lblNome = new Label
        {
            Text = "Usuário",
            ForeColor = Slate700,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(30, 20)
        };

        _txtNome = new TextBox
        {
            Location = new Point(30, 44),
            Size = new Size(380, 30),
            Font = new Font("Segoe UI", 10.5F),
            PlaceholderText = "Digite seu usuário (ex.: admin)"
        };

        var lblSenha = new Label
        {
            Text = "Senha",
            ForeColor = Slate700,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(30, 88)
        };

        _txtSenha = new TextBox
        {
            Location = new Point(30, 112),
            Size = new Size(380, 30),
            Font = new Font("Segoe UI", 10.5F),
            UseSystemPasswordChar = true,
            PlaceholderText = "Digite sua senha"
        };

        _btnEntrar = new Button
        {
            Text = "Entrar",
            Location = new Point(30, 160),
            Size = new Size(380, 40),
            BackColor = Emerald600,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnEntrar.FlatAppearance.BorderSize = 0;
        _btnEntrar.FlatAppearance.MouseOverBackColor = Emerald700;
        _btnEntrar.Click += async (_, _) => await EntrarAsync();

        var lblDica = new Label
        {
            Text = "Credencial inicial: admin / admin123",
            ForeColor = Slate500,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            AutoSize = true,
            Location = new Point(30, 212)
        };

        _lblMensagem = new Label
        {
            Text = string.Empty,
            ForeColor = Red600,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
            Location = new Point(30, 236),
            Size = new Size(380, 62),
            AutoEllipsis = false
        };

        pnlBody.Controls.Add(lblNome);
        pnlBody.Controls.Add(_txtNome);
        pnlBody.Controls.Add(lblSenha);
        pnlBody.Controls.Add(_txtSenha);
        pnlBody.Controls.Add(_btnEntrar);
        pnlBody.Controls.Add(lblDica);
        pnlBody.Controls.Add(_lblMensagem);

        Controls.Add(pnlBody);
        Controls.Add(pnlAccent);
        Controls.Add(pnlHeader);
        Controls.Add(pnlFooter);

        AcceptButton = _btnEntrar;
        Shown += (_, _) => _txtNome.Focus();
    }

    private async Task EntrarAsync()
    {
        _lblMensagem.Text = string.Empty;

        var nome = _txtNome.Text.Trim();
        var senha = _txtSenha.Text;

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(senha))
        {
            _lblMensagem.Text = "Informe o usuário e a senha para entrar.";
            return;
        }

        AlternarEstadoCarregamento(true);
        try
        {
            var resultado = await _apiService.LoginAsync(nome, senha);
            if (!resultado.IsSuccess)
            {
                _lblMensagem.Text = resultado.ErrorMessage ?? "Falha ao autenticar.";
                return;
            }

            Hide();
            using var formUsuarios = new FormUsuarios(_apiService);
            var dialogResult = formUsuarios.ShowDialog(this);

            if (dialogResult == DialogResult.Retry)
            {
                // Usuário clicou em "Sair"
                _apiService.EncerrarSessao();
                _txtSenha.Clear();
                _lblMensagem.Text = string.Empty;
                Show();
                _txtNome.Focus();
                _txtNome.SelectAll();
            }
            else
            {
                Close();
            }
        }
        finally
        {
            AlternarEstadoCarregamento(false);
        }
    }

    private void AlternarEstadoCarregamento(bool carregando)
    {
        _btnEntrar.Enabled = !carregando;
        _btnEntrar.Text = carregando ? "Autenticando..." : "Entrar";
        _txtNome.Enabled = !carregando;
        _txtSenha.Enabled = !carregando;
        Cursor = carregando ? Cursors.WaitCursor : Cursors.Default;
    }
}
