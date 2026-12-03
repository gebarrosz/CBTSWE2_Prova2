// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Tela principal de CRUD de Usuários da aplicação Desktop WinForms.
// ============================================================================

using CBTSWE2_Prova2.Desktop.Services;
using CBTSWE2_Prova2.Domain.DTOs;

namespace CBTSWE2_Prova2.Desktop.Forms;

public sealed class FormUsuarios : Form
{
    private readonly ApiService _apiService;

    private readonly TextBox _txtBusca;
    private readonly Button _btnBuscar;
    private readonly Button _btnAtualizar;
    private readonly DataGridView _dgvUsuarios;

    private readonly Label _lblModoFormulario;
    private readonly TextBox _txtNome;
    private readonly TextBox _txtSenha;
    private readonly Label _lblDicaSenha;
    private readonly CheckBox _chkAtivo;
    private readonly Button _btnSalvar;
    private readonly Button _btnLimpar;
    private readonly Button _btnExcluir;

    private readonly ToolStripStatusLabel _lblStatusUsuario;
    private readonly ToolStripStatusLabel _lblStatusContagem;

    private int? _usuarioSelecionadoId;
    private bool _carregandoGrid;

    private static readonly Color Slate900 = Color.FromArgb(15, 23, 42);
    private static readonly Color Slate800 = Color.FromArgb(30, 41, 59);
    private static readonly Color Slate700 = Color.FromArgb(51, 65, 85);
    private static readonly Color Slate500 = Color.FromArgb(100, 116, 139);
    private static readonly Color Slate200 = Color.FromArgb(226, 232, 240);
    private static readonly Color Slate50 = Color.FromArgb(248, 250, 252);
    private static readonly Color Emerald600 = Color.FromArgb(5, 150, 105);
    private static readonly Color Emerald700 = Color.FromArgb(4, 120, 87);
    private static readonly Color Red600 = Color.FromArgb(220, 38, 38);

    public FormUsuarios(ApiService apiService)
    {
        _apiService = apiService;

        Text = "CBTSWE2 - Prova II | Gestão de Usuários";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(940, 580);
        Size = new Size(1040, 640);
        BackColor = Slate50;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // Cabeçalho superior
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Slate900,
            Padding = new Padding(20, 12, 20, 12)
        };

        var lblTitulo = new Label
        {
            Text = "Gestão de Usuários",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 12)
        };

        var lblSub = new Label
        {
            Text = "Cadastro, edição, ativação/inativação e exclusão via API REST",
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(21, 39)
        };

        var btnSair = new Button
        {
            Text = "Sair",
            Size = new Size(88, 34),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(pnlHeader.Width - 108, 17),
            BackColor = Slate800,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            Cursor = Cursors.Hand
        };
        btnSair.FlatAppearance.BorderColor = Slate700;
        btnSair.Click += (_, _) =>
        {
            DialogResult = DialogResult.Retry;
            Close();
        };

        var lblLogado = new Label
        {
            Text = $"Conectado: #{_apiService.UsuarioLogadoId} - {_apiService.UsuarioLogadoNome}",
            ForeColor = Color.FromArgb(167, 243, 208),
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            AutoSize = false,
            Size = new Size(280, 34),
            TextAlign = ContentAlignment.MiddleRight,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(pnlHeader.Width - 400, 17)
        };

        pnlHeader.Controls.Add(lblTitulo);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(lblLogado);
        pnlHeader.Controls.Add(btnSair);

        var pnlAccent = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = Emerald600
        };

        // StatusStrip inferior
        var statusStrip = new StatusStrip
        {
            BackColor = Color.White,
            SizingGrip = false
        };

        _lblStatusUsuario = new ToolStripStatusLabel
        {
            Text = $"Usuário logado: {_apiService.UsuarioLogadoNome} (#{_apiService.UsuarioLogadoId})",
            ForeColor = Slate700
        };

        _lblStatusContagem = new ToolStripStatusLabel
        {
            Text = " | 0 usuário(s)",
            ForeColor = Slate500
        };

        var lblStatusAutores = new ToolStripStatusLabel
        {
            Text = "Luiz Felipe Gonçalves da Silva • Geovanna Barros de Assunção",
            ForeColor = Slate500,
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        };

        statusStrip.Items.Add(_lblStatusUsuario);
        statusStrip.Items.Add(_lblStatusContagem);
        statusStrip.Items.Add(lblStatusAutores);

        // Layout principal em 2 colunas (Esquerda: Grid | Direita: Formulário)
        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(18, 16, 18, 16),
            BackColor = Slate50
        };
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Painel esquerdo (Busca + Grid)
        var pnlEsquerdo = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 14, 0)
        };

        var pnlBusca = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 0, 0, 10)
        };

        _txtBusca = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "Filtrar usuários pelo nome..."
        };
        _txtBusca.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CarregarUsuariosAsync();
            }
        };

        _btnBuscar = new Button
        {
            Text = "Buscar",
            Dock = DockStyle.Right,
            Width = 86,
            BackColor = Slate800,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            Cursor = Cursors.Hand
        };
        _btnBuscar.FlatAppearance.BorderSize = 0;
        _btnBuscar.Click += async (_, _) => await CarregarUsuariosAsync();

        var espaco1 = new Panel { Dock = DockStyle.Right, Width = 8 };

        _btnAtualizar = new Button
        {
            Text = "Atualizar",
            Dock = DockStyle.Right,
            Width = 92,
            BackColor = Color.White,
            ForeColor = Slate700,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            Cursor = Cursors.Hand
        };
        _btnAtualizar.FlatAppearance.BorderColor = Slate200;
        _btnAtualizar.Click += async (_, _) =>
        {
            _txtBusca.Clear();
            await CarregarUsuariosAsync();
        };

        var espaco2 = new Panel { Dock = DockStyle.Right, Width = 8 };

        pnlBusca.Controls.Add(_txtBusca);
        pnlBusca.Controls.Add(espaco2);
        pnlBusca.Controls.Add(_btnBuscar);
        pnlBusca.Controls.Add(espaco1);
        pnlBusca.Controls.Add(_btnAtualizar);

        _dgvUsuarios = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Slate200,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            RowTemplate = { Height = 34 }
        };

        _dgvUsuarios.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Slate900,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Padding = new Padding(8, 6, 8, 6),
            SelectionBackColor = Slate900
        };
        _dgvUsuarios.ColumnHeadersHeight = 38;
        _dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        _dgvUsuarios.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Slate900,
            SelectionBackColor = Color.FromArgb(209, 250, 229),
            SelectionForeColor = Slate900,
            Padding = new Padding(8, 0, 8, 0),
            Font = new Font("Segoe UI", 9.5F)
        };
        _dgvUsuarios.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Slate50
        };

        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Id",
            HeaderText = "ID",
            DataPropertyName = nameof(UsuarioRow.Id),
            Width = 70
        });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Nome",
            HeaderText = "Nome do Usuário",
            DataPropertyName = nameof(UsuarioRow.Nome),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Status",
            HeaderText = "Status",
            DataPropertyName = nameof(UsuarioRow.StatusTexto),
            Width = 110
        });

        _dgvUsuarios.CellFormatting += (_, e) =>
        {
            if (_dgvUsuarios.Columns[e.ColumnIndex].Name == "Status" && e.Value is string texto && e.CellStyle is not null)
            {
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.ForeColor = texto == "Ativo" ? Emerald700 : Red600;
            }
        };

        _dgvUsuarios.SelectionChanged += (_, _) => PreencherFormularioDaSelecao();

        pnlEsquerdo.Controls.Add(_dgvUsuarios);
        pnlEsquerdo.Controls.Add(pnlBusca);

        // Painel direito (Card de Formulário)
        var pnlCardForm = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20),
            BorderStyle = BorderStyle.FixedSingle
        };

        var formFlow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 9
        };
        formFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        _lblModoFormulario = new Label
        {
            Text = "Novo Usuário",
            ForeColor = Slate900,
            Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14)
        };

        var lblNome = new Label
        {
            Text = "Nome de usuário",
            ForeColor = Slate700,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };

        _txtNome = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 0, 0, 12),
            PlaceholderText = "Mínimo de 3 caracteres"
        };

        var lblSenha = new Label
        {
            Text = "Senha",
            ForeColor = Slate700,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };

        _txtSenha = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            UseSystemPasswordChar = true,
            Margin = new Padding(0, 0, 0, 4),
            PlaceholderText = "Mínimo de 4 caracteres"
        };

        _lblDicaSenha = new Label
        {
            Text = "Obrigatória no cadastro de novos usuários.",
            ForeColor = Slate500,
            Font = new Font("Segoe UI", 8.2F, FontStyle.Italic),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14)
        };

        _chkAtivo = new CheckBox
        {
            Text = "Usuário ativo (pode acessar API, Desktop e Web)",
            Checked = true,
            ForeColor = Slate900,
            Font = new Font("Segoe UI Semibold", 9.3F, FontStyle.Regular),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 18)
        };

        _btnSalvar = new Button
        {
            Text = "Cadastrar Usuário",
            Dock = DockStyle.Fill,
            Height = 38,
            BackColor = Emerald600,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 8)
        };
        _btnSalvar.FlatAppearance.BorderSize = 0;
        _btnSalvar.FlatAppearance.MouseOverBackColor = Emerald700;
        _btnSalvar.Click += async (_, _) => await SalvarUsuarioAsync();

        var pnlBotoesSecundarios = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Height = 36,
            Margin = new Padding(0)
        };
        pnlBotoesSecundarios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlBotoesSecundarios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        _btnLimpar = new Button
        {
            Text = "Novo / Limpar",
            Dock = DockStyle.Fill,
            BackColor = Slate50,
            ForeColor = Slate700,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 4, 0)
        };
        _btnLimpar.FlatAppearance.BorderColor = Slate200;
        _btnLimpar.Click += (_, _) => LimparFormulario();

        _btnExcluir = new Button
        {
            Text = "Excluir",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            ForeColor = Red600,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
            Cursor = Cursors.Hand,
            Enabled = false,
            Margin = new Padding(4, 0, 0, 0)
        };
        _btnExcluir.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        _btnExcluir.Click += async (_, _) => await ExcluirUsuarioAsync();

        pnlBotoesSecundarios.Controls.Add(_btnLimpar, 0, 0);
        pnlBotoesSecundarios.Controls.Add(_btnExcluir, 1, 0);

        formFlow.Controls.Add(_lblModoFormulario);
        formFlow.Controls.Add(lblNome);
        formFlow.Controls.Add(_txtNome);
        formFlow.Controls.Add(lblSenha);
        formFlow.Controls.Add(_txtSenha);
        formFlow.Controls.Add(_lblDicaSenha);
        formFlow.Controls.Add(_chkAtivo);
        formFlow.Controls.Add(_btnSalvar);
        formFlow.Controls.Add(pnlBotoesSecundarios);

        pnlCardForm.Controls.Add(formFlow);

        mainLayout.Controls.Add(pnlEsquerdo, 0, 0);
        mainLayout.Controls.Add(pnlCardForm, 1, 0);

        Controls.Add(mainLayout);
        Controls.Add(pnlAccent);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        Shown += async (_, _) => await CarregarUsuariosAsync();
    }

    private async Task CarregarUsuariosAsync()
    {
        _carregandoGrid = true;
        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await _apiService.ListarUsuariosAsync(_txtBusca.Text);
            if (TratarSessaoExpirada(result.IsUnauthorized, result.ErrorMessage))
            {
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.ErrorMessage ?? "Erro ao carregar usuários.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var lista = (result.Data ?? [])
                .Select(u => new UsuarioRow(u.Id, u.Nome, u.Status))
                .ToList();

            _dgvUsuarios.DataSource = lista;
            _dgvUsuarios.ClearSelection();
            _lblStatusContagem.Text = $" | {lista.Count} usuário(s)";
        }
        finally
        {
            _carregandoGrid = false;
            Cursor = Cursors.Default;
        }
    }

    private void PreencherFormularioDaSelecao()
    {
        if (_carregandoGrid || _dgvUsuarios.SelectedRows.Count == 0)
        {
            return;
        }

        if (_dgvUsuarios.SelectedRows[0].DataBoundItem is not UsuarioRow row)
        {
            return;
        }

        _usuarioSelecionadoId = row.Id;
        _lblModoFormulario.Text = $"Editar Usuário #{row.Id}";
        _txtNome.Text = row.Nome;
        _txtSenha.Clear();
        _lblDicaSenha.Text = "Deixe em branco para manter a senha atual.";
        _chkAtivo.Checked = row.Status;
        _btnSalvar.Text = "Salvar Alterações";
        _btnExcluir.Enabled = true;
    }

    private void LimparFormulario()
    {
        _usuarioSelecionadoId = null;
        _dgvUsuarios.ClearSelection();
        _lblModoFormulario.Text = "Novo Usuário";
        _txtNome.Clear();
        _txtSenha.Clear();
        _lblDicaSenha.Text = "Obrigatória no cadastro de novos usuários.";
        _chkAtivo.Checked = true;
        _btnSalvar.Text = "Cadastrar Usuário";
        _btnExcluir.Enabled = false;
        _txtNome.Focus();
    }

    private async Task SalvarUsuarioAsync()
    {
        var nome = _txtNome.Text.Trim();
        var senha = _txtSenha.Text;

        if (nome.Length < 3)
        {
            MessageBox.Show("O nome de usuário deve ter pelo menos 3 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtNome.Focus();
            return;
        }

        if (_usuarioSelecionadoId is null)
        {
            if (senha.Length < 4)
            {
                MessageBox.Show("A senha deve ter pelo menos 4 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtSenha.Focus();
                return;
            }

            AlternarBotoesFormulario(false);
            try
            {
                var result = await _apiService.CriarUsuarioAsync(new UsuarioCreateRequest
                {
                    Nome = nome,
                    Senha = senha,
                    Status = _chkAtivo.Checked
                });

                if (TratarSessaoExpirada(result.IsUnauthorized, result.ErrorMessage))
                {
                    return;
                }

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Erro ao cadastrar usuário.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show($"Usuário '{result.Data?.Nome}' cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarUsuariosAsync();
                LimparFormulario();
            }
            finally
            {
                AlternarBotoesFormulario(true);
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(senha) && senha.Length < 4)
            {
                MessageBox.Show("A nova senha deve ter pelo menos 4 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtSenha.Focus();
                return;
            }

            AlternarBotoesFormulario(false);
            try
            {
                var id = _usuarioSelecionadoId.Value;
                var result = await _apiService.AtualizarUsuarioAsync(id, new UsuarioUpdateRequest
                {
                    Nome = nome,
                    Senha = string.IsNullOrWhiteSpace(senha) ? null : senha,
                    Status = _chkAtivo.Checked
                });

                if (TratarSessaoExpirada(result.IsUnauthorized, result.ErrorMessage))
                {
                    return;
                }

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage ?? "Erro ao atualizar usuário.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show($"Usuário #{id} atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CarregarUsuariosAsync();
                LimparFormulario();
            }
            finally
            {
                AlternarBotoesFormulario(true);
            }
        }
    }

    private async Task ExcluirUsuarioAsync()
    {
        if (_usuarioSelecionadoId is null)
        {
            return;
        }

        var id = _usuarioSelecionadoId.Value;
        var nome = _txtNome.Text.Trim();

        var confirmacao = MessageBox.Show(
            $"Deseja realmente excluir o usuário #{id} ({nome})?",
            "Confirmar Exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes)
        {
            return;
        }

        AlternarBotoesFormulario(false);
        try
        {
            var result = await _apiService.ExcluirUsuarioAsync(id);
            if (TratarSessaoExpirada(result.IsUnauthorized, result.ErrorMessage))
            {
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.ErrorMessage ?? "Não foi possível excluir o usuário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Usuário #{id} excluído com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CarregarUsuariosAsync();
            LimparFormulario();
        }
        finally
        {
            AlternarBotoesFormulario(true);
        }
    }

    private bool TratarSessaoExpirada(bool isUnauthorized, string? message)
    {
        if (!isUnauthorized)
        {
            return false;
        }

        MessageBox.Show(message ?? "Sua sessão expirou. Faça login novamente.", "Sessão Expirada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        DialogResult = DialogResult.Retry;
        Close();
        return true;
    }

    private void AlternarBotoesFormulario(bool habilitado)
    {
        _btnSalvar.Enabled = habilitado;
        _btnLimpar.Enabled = habilitado;
        _btnExcluir.Enabled = habilitado && _usuarioSelecionadoId is not null;
        Cursor = habilitado ? Cursors.Default : Cursors.WaitCursor;
    }

    private sealed class UsuarioRow(int id, string nome, bool status)
    {
        public int Id { get; } = id;
        public string Nome { get; } = nome;
        public bool Status { get; } = status;
        public string StatusTexto => Status ? "Ativo" : "Inativo";
    }
}
