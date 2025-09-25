namespace ControleFuncionarios.Domain.Entities
{
    public class Funcionario
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Cargo { get; set; } = string.Empty;

        public string Departamento { get; set; } = string.Empty;

        public DateTime DataContratacao { get; set; }

        public Funcionario() { }

        public Funcionario(string nome, string cargo, string departamento, DateTime dataContratacao)
        {
            Nome = nome;
            Cargo = cargo;
            Departamento = departamento;
            DataContratacao = dataContratacao;
        }

        public void AtualizarDados(string novoNome, string novoCargo, string novoDepartamento)
        {
            Nome = novoNome;
            Cargo = novoCargo;
            Departamento = novoDepartamento;
        }
    }
}