using ControleFuncionarios.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ControleFuncionarios.Application.Interfaces
{
    public interface IFuncionarioService
    {
        Task AddFuncionarioAsync(CreateFuncionarioDto funcionarioDto);

        Task UpdateFuncionarioAsync(UpdateFuncionarioDto funcionarioDto);

        Task DeleteFuncionarioAsync(int id);

        Task<FuncionarioDto?> GetFuncionarioByIdAsync(int id);

        Task<IEnumerable<FuncionarioDto>> GetAllFuncionariosAsync();

        Task<IEnumerable<FuncionarioDto>> FilterFuncionariosAsync(string? cargo, string? departamento);
    }
}