using ControleFuncionarios.Application.DTOs;
using ControleFuncionarios.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControleFuncionarios.GUI
{
    public partial class FormMain : Form
    {
        private readonly IFuncionarioService _funcionarioService;
        private DataGridView _dataGridView;
        private Button _btnAdd;
        private Button _btnEdit;
        private Button _btnDelete;
        private Button _btnFilter;
        private TextBox _txtFilterCargo;
        private TextBox _txtFilterDepartamento;
        private Label _lblFilterCargo;
        private Label _lblFilterDepartamento;

        public FormMain(IFuncionarioService funcionarioService)
        {
            _funcionarioService = funcionarioService;
            InitializeComponent();
            SetupLayout();
            LoadFuncionariosAsync();
        }

        private void InitializeComponent()
        {
            this.Text = "Controle de Funcionários";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupLayout()
        {
            _dataGridView = new DataGridView
            {
                Name = "dataGridViewFuncionarios",
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(_dataGridView);

            _btnAdd = new Button { Text = "Adicionar", Location = new Point(10, 320), Width = 100 };
            _btnAdd.Click += async (sender, e) => await AddFuncionario_Click();
            this.Controls.Add(_btnAdd);

            _btnEdit = new Button { Text = "Editar", Location = new Point(120, 320), Width = 100 };
            _btnEdit.Click += async (sender, e) => await EditFuncionario_Click();
            this.Controls.Add(_btnEdit);

            _btnDelete = new Button { Text = "Excluir", Location = new Point(230, 320), Width = 100 };
            _btnDelete.Click += async (sender, e) => await DeleteFuncionario_Click();
            this.Controls.Add(_btnDelete);

            // Controles de Filtro
            _lblFilterCargo = new Label { Text = "Cargo:", Location = new Point(10, 360), AutoSize = true };
            this.Controls.Add(_lblFilterCargo);

            _txtFilterCargo = new TextBox { Location = new Point(100, 355), Width = 150 };
            this.Controls.Add(_txtFilterCargo);

            _lblFilterDepartamento = new Label { Text = "Departamento:", Location = new Point(260, 360), AutoSize = true };
            this.Controls.Add(_lblFilterDepartamento);

            _txtFilterDepartamento = new TextBox { Location = new Point(370, 355), Width = 150 };
            this.Controls.Add(_txtFilterDepartamento);

            _btnFilter = new Button { Text = "Filtrar", Location = new Point(530, 355), Width = 100 };
            _btnFilter.Click += async (sender, e) => await FilterFuncionarios_Click();
            this.Controls.Add(_btnFilter);
        }

        private async Task LoadFuncionariosAsync()
        {
            try
            {
                IEnumerable<FuncionarioDto> funcionarios = await _funcionarioService.GetAllFuncionariosAsync();
                _dataGridView.DataSource = new List<FuncionarioDto>(funcionarios);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar funcionários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AddFuncionario_Click()
        {
            using (var form = new FormFuncionarioDetail(null, _funcionarioService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    await LoadFuncionariosAsync();
                }
            }
        }

        private async Task EditFuncionario_Click()
        {
            if (_dataGridView.SelectedRows.Count > 0)
            {
                var selectedFuncionario = _dataGridView.SelectedRows[0].DataBoundItem as FuncionarioDto;
                if (selectedFuncionario != null)
                {
                    using (var form = new FormFuncionarioDetail(selectedFuncionario, _funcionarioService))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            await LoadFuncionariosAsync();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um funcionário para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async Task DeleteFuncionario_Click()
        {
            if (_dataGridView.SelectedRows.Count > 0)
            {
                var selectedFuncionario = _dataGridView.SelectedRows[0].DataBoundItem as FuncionarioDto;
                if (selectedFuncionario != null)
                {
                    if (MessageBox.Show($"Deseja realmente excluir o funcionário {selectedFuncionario.Nome}?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            await _funcionarioService.DeleteFuncionarioAsync(selectedFuncionario.Id);
                            MessageBox.Show("Funcionário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadFuncionariosAsync();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Erro ao excluir funcionário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um funcionário para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async Task FilterFuncionarios_Click()
        {
            try
            {
                string? cargo = string.IsNullOrWhiteSpace(_txtFilterCargo.Text) ? null : _txtFilterCargo.Text;
                string? departamento = string.IsNullOrWhiteSpace(_txtFilterDepartamento.Text) ? null : _txtFilterDepartamento.Text;

                IEnumerable<FuncionarioDto> funcionarios = await _funcionarioService.FilterFuncionariosAsync(cargo, departamento);
                _dataGridView.DataSource = new List<FuncionarioDto>(funcionarios);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao filtrar funcionários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}