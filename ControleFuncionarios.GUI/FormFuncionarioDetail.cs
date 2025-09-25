using ControleFuncionarios.Application.DTOs;
using ControleFuncionarios.Application.Interfaces;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControleFuncionarios.GUI
{
    public partial class FormFuncionarioDetail : Form
    {
        private readonly IFuncionarioService _funcionarioService;
        private FuncionarioDto? _funcionarioToEdit;

        private TextBox _txtNome;
        private TextBox _txtCargo;
        private TextBox _txtDepartamento;
        private DateTimePicker _dtpDataContratacao;
        private Button _btnSave;
        private Button _btnCancel;

        public FormFuncionarioDetail(FuncionarioDto? funcionarioToEdit, IFuncionarioService funcionarioService)
        {
            _funcionarioToEdit = funcionarioToEdit;
            _funcionarioService = funcionarioService;

            InitializeComponent();
            SetupLayout();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _funcionarioToEdit == null ? "Adicionar Funcionário" : "Editar Funcionário";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
        }

        private void SetupLayout()
        {
            int yPos = 20;
            int lblX = 20;
            int txtX = 150;
            int width = 200;
            int height = 25;
            int spacing = 40;

            this.Controls.Add(new Label { Text = "Nome:", Location = new Point(lblX, yPos), AutoSize = true });
            _txtNome = new TextBox { Location = new Point(txtX, yPos - 3), Width = width, Height = height };
            this.Controls.Add(_txtNome);
            yPos += spacing;

            this.Controls.Add(new Label { Text = "Cargo:", Location = new Point(lblX, yPos), AutoSize = true });
            _txtCargo = new TextBox { Location = new Point(txtX, yPos - 3), Width = width, Height = height };
            this.Controls.Add(_txtCargo);
            yPos += spacing;

            this.Controls.Add(new Label { Text = "Departamento:", Location = new Point(lblX, yPos), AutoSize = true });
            _txtDepartamento = new TextBox { Location = new Point(txtX, yPos - 3), Width = width, Height = height };
            this.Controls.Add(_txtDepartamento);
            yPos += spacing;

            this.Controls.Add(new Label { Text = "Data Contratação:", Location = new Point(lblX, yPos), AutoSize = true });
            _dtpDataContratacao = new DateTimePicker { Location = new Point(txtX, yPos - 3), Width = width, Height = height, Format = DateTimePickerFormat.Short };
            this.Controls.Add(_dtpDataContratacao);
            yPos += spacing + 10; // Mais espaço para os botões

            _btnSave = new Button { Text = "Salvar", Location = new Point(txtX, yPos), Width = 90, Height = 30, DialogResult = DialogResult.OK };
            _btnSave.Click += async (sender, e) => await SaveFuncionario_Click();
            this.Controls.Add(_btnSave);

            _btnCancel = new Button { Text = "Cancelar", Location = new Point(txtX + 110, yPos), Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            this.Controls.Add(_btnCancel);
        }

        private void LoadData()
        {
            if (_funcionarioToEdit != null)
            {
                _txtNome.Text = _funcionarioToEdit.Nome;
                _txtCargo.Text = _funcionarioToEdit.Cargo;
                _txtDepartamento.Text = _funcionarioToEdit.Departamento;
                _dtpDataContratacao.Value = _funcionarioToEdit.DataContratacao;
            }
            else
            {
                _dtpDataContratacao.Value = DateTime.Today;
            }
        }

        private async Task SaveFuncionario_Click()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_txtNome.Text) || string.IsNullOrWhiteSpace(_txtCargo.Text) || string.IsNullOrWhiteSpace(_txtDepartamento.Text))
                {
                    MessageBox.Show("Todos os campos são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }

                if (_funcionarioToEdit == null)
                {
                    var createDto = new CreateFuncionarioDto
                    {
                        Nome = _txtNome.Text,
                        Cargo = _txtCargo.Text,
                        Departamento = _txtDepartamento.Text,
                        DataContratacao = _dtpDataContratacao.Value
                    };
                    await _funcionarioService.AddFuncionarioAsync(createDto);
                    MessageBox.Show("Funcionário adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var updateDto = new UpdateFuncionarioDto
                    {
                        Id = _funcionarioToEdit.Id,
                        Nome = _txtNome.Text,
                        Cargo = _txtCargo.Text,
                        Departamento = _txtDepartamento.Text,
                        DataContratacao = _dtpDataContratacao.Value
                    };
                    await _funcionarioService.UpdateFuncionarioAsync(updateDto);
                    MessageBox.Show("Funcionário atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar funcionário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}