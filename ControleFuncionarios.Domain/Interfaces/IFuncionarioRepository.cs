using ControleFuncionarios.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ControleFuncionarios.Domain.Interfaces
{

    public interface IFuncionarioRepository
    {
        Task AddAsync(Funcionario funcionario);

        Task UpdateAsync(Funcionario funcionario);

        Task DeleteAsync(int id);

        Task<Funcionario?> GetByIdAsync(int id);

        Task<IEnumerable<Funcionario>> GetAllAsync();

        Task<IEnumerable<Funcionario>> FilterAsync(string? cargo, string? departamento);
    }
}