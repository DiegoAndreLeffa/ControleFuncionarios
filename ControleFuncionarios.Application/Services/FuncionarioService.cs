using ControleFuncionarios.Application.DTOs;
using ControleFuncionarios.Application.Interfaces;
using ControleFuncionarios.Domain.Entities;
using ControleFuncionarios.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleFuncionarios.Application.Services
{
	public class FuncionarioService : IFuncionarioService
	{
		private readonly IFuncionarioRepository _funcionarioRepository;

		public FuncionarioService(IFuncionarioRepository funcionarioRepository)
		{
			_funcionarioRepository = funcionarioRepository;
		}

		// Adiciona um novo funcionário.
		public async Task AddFuncionarioAsync(CreateFuncionarioDto funcionarioDto)
		{
			var funcionario = new Funcionario(
				funcionarioDto.Nome,
				funcionarioDto.Cargo,
				funcionarioDto.Departamento,
				funcionarioDto.DataContratacao
			);

			await _funcionarioRepository.AddAsync(funcionario);
		}

		public async Task UpdateFuncionarioAsync(UpdateFuncionarioDto funcionarioDto)
		{
			var funcionario = await _funcionarioRepository.GetByIdAsync(funcionarioDto.Id);

			if (funcionario == null)
			{
				return;
			}

			funcionario.AtualizarDados(
				funcionarioDto.Nome,
				funcionarioDto.Cargo,
				funcionarioDto.Departamento
			);
			funcionario.DataContratacao = funcionarioDto.DataContratacao;

			await _funcionarioRepository.UpdateAsync(funcionario);
		}

		public async Task DeleteFuncionarioAsync(int id)
		{
			await _funcionarioRepository.DeleteAsync(id);
		}

		public async Task<FuncionarioDto?> GetFuncionarioByIdAsync(int id)
		{
			var funcionario = await _funcionarioRepository.GetByIdAsync(id);

			return funcionario == null ? null : new FuncionarioDto
			{
				Id = funcionario.Id,
				Nome = funcionario.Nome,
				Cargo = funcionario.Cargo,
				Departamento = funcionario.Departamento,
				DataContratacao = funcionario.DataContratacao
			};
		}

		public async Task<IEnumerable<FuncionarioDto>> GetAllFuncionariosAsync()
		{
			var funcionarios = await _funcionarioRepository.GetAllAsync();
			return funcionarios.Select(f => new FuncionarioDto
			{
				Id = f.Id,
				Nome = f.Nome,
				Cargo = f.Cargo,
				Departamento = f.Departamento,
				DataContratacao = f.DataContratacao
			}).ToList();
		}

		public async Task<IEnumerable<FuncionarioDto>> FilterFuncionariosAsync(string? cargo, string? departamento)
		{
			var funcionarios = await _funcionarioRepository.FilterAsync(cargo, departamento);
			return funcionarios.Select(f => new FuncionarioDto
			{
				Id = f.Id,
				Nome = f.Nome,
				Cargo = f.Cargo,
				Departamento = f.Departamento,
				DataContratacao = f.DataContratacao
			}).ToList();
		}
	}
}