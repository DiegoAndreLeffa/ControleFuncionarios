using ControleFuncionarios.Domain.Entities;
using ControleFuncionarios.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleFuncionarios.Infrastructure.Repositories
{
    public class FuncionarioRepositoryInMemory : IFuncionarioRepository
    {
        private static List<Funcionario> _funcionarios = new List<Funcionario>();
        private static int _nextId = 1;

        static FuncionarioRepositoryInMemory()
        {
            if (!_funcionarios.Any())
            {
                _funcionarios.Add(new Funcionario { Id = _nextId++, Nome = "João Silva", Cargo = "Desenvolvedor", Departamento = "TI", DataContratacao = new DateTime(2020, 1, 15) });
                _funcionarios.Add(new Funcionario { Id = _nextId++, Nome = "Maria Oliveira", Cargo = "Analista", Departamento = "RH", DataContratacao = new DateTime(2019, 5, 20) });
                _funcionarios.Add(new Funcionario { Id = _nextId++, Nome = "Carlos Santos", Cargo = "Gerente", Departamento = "Vendas", DataContratacao = new DateTime(2021, 3, 10) });
                _funcionarios.Add(new Funcionario { Id = _nextId++, Nome = "Ana Souza", Cargo = "Desenvolvedor", Departamento = "TI", DataContratacao = new DateTime(2022, 7, 1) });
            }
        }


        // Adiciona um novo funcionário.
        public Task AddAsync(Funcionario funcionario)
        {
            funcionario.Id = _nextId++;
            _funcionarios.Add(funcionario);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Funcionario funcionario)
        {
            var existingFuncionario = _funcionarios.FirstOrDefault(f => f.Id == funcionario.Id);
            if (existingFuncionario != null)
            {
                existingFuncionario.Nome = funcionario.Nome;
                existingFuncionario.Cargo = funcionario.Cargo;
                existingFuncionario.Departamento = funcionario.Departamento;
                existingFuncionario.DataContratacao = funcionario.DataContratacao;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            _funcionarios.RemoveAll(f => f.Id == id);
            return Task.CompletedTask;
        }

        public Task<Funcionario?> GetByIdAsync(int id)
        {
            var funcionario = _funcionarios.FirstOrDefault(f => f.Id == id);
            return Task.FromResult(funcionario);
        }

        public Task<IEnumerable<Funcionario>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Funcionario>>(_funcionarios.AsEnumerable());
        }

        public Task<IEnumerable<Funcionario>> FilterAsync(string? cargo, string? departamento)
        {
            IEnumerable<Funcionario> query = _funcionarios;

            if (!string.IsNullOrWhiteSpace(cargo))
            {
                query = query.Where(f => f.Cargo.Contains(cargo, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(departamento))
            {
                query = query.Where(f => f.Departamento.Contains(departamento, StringComparison.OrdinalIgnoreCase));
            }

            return Task.FromResult(query.AsEnumerable());
        }
    }
}