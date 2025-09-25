using Xunit;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ControleFuncionarios.Application.DTOs;
using ControleFuncionarios.Application.Services;
using ControleFuncionarios.Domain.Entities;
using ControleFuncionarios.Domain.Interfaces;

namespace ControleFuncionarios.Tests.Application
{
    public class FuncionarioServiceTests
    {
        private readonly Mock<IFuncionarioRepository> _mockFuncionarioRepository;
        private readonly FuncionarioService _funcionarioService;

        public FuncionarioServiceTests()
        {
            _mockFuncionarioRepository = new Mock<IFuncionarioRepository>();
            _funcionarioService = new FuncionarioService(_mockFuncionarioRepository.Object);
        }

        [Fact]
        public async Task AddFuncionarioAsync_ShouldCallRepositoryAdd()
        {
            var createDto = new CreateFuncionarioDto
            {
                Nome = "Novo Teste",
                Cargo = "QA",
                Departamento = "Desenvolvimento",
                DataContratacao = DateTime.Today
            };

            await _funcionarioService.AddFuncionarioAsync(createDto);

            _mockFuncionarioRepository.Verify(
                r => r.AddAsync(It.Is<Funcionario>(f => f.Nome == createDto.Nome && f.Cargo == createDto.Cargo)),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateFuncionarioAsync_ShouldCallRepositoryUpdate()
        {
            var existingFuncionario = new Funcionario { Id = 1, Nome = "Old Name", Cargo = "Old Cargo", Departamento = "Old Dept", DataContratacao = DateTime.Today };
            var updateDto = new UpdateFuncionarioDto
            {
                Id = 1,
                Nome = "Updated Name",
                Cargo = "Updated Cargo",
                Departamento = "Updated Dept",
                DataContratacao = DateTime.Today.AddDays(-1)
            };

            _mockFuncionarioRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingFuncionario);

            await _funcionarioService.UpdateFuncionarioAsync(updateDto);

            _mockFuncionarioRepository.Verify(
                r => r.UpdateAsync(It.Is<Funcionario>(f =>
                    f.Id == updateDto.Id &&
                    f.Nome == updateDto.Nome &&
                    f.Cargo == updateDto.Cargo &&
                    f.Departamento == updateDto.Departamento
                )),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteFuncionarioAsync_ShouldCallRepositoryDelete()
        {
            var funcionarioIdToDelete = 1;

            await _funcionarioService.DeleteFuncionarioAsync(funcionarioIdToDelete);

            _mockFuncionarioRepository.Verify(r => r.DeleteAsync(funcionarioIdToDelete), Times.Once);
        }

        [Fact]
        public async Task GetFuncionarioByIdAsync_ShouldReturnCorrectFuncionarioDto()
        {
            var funcionarioId = 1;
            var domainFuncionario = new Funcionario { Id = funcionarioId, Nome = "Test 1", Cargo = "Dev", Departamento = "IT", DataContratacao = DateTime.Now };
            _mockFuncionarioRepository.Setup(r => r.GetByIdAsync(funcionarioId)).ReturnsAsync(domainFuncionario);

            var result = await _funcionarioService.GetFuncionarioByIdAsync(funcionarioId);

            Assert.NotNull(result);
            Assert.Equal(funcionarioId, result?.Id);
            Assert.Equal(domainFuncionario.Nome, result?.Nome);
        }

        [Fact]
        public async Task GetAllFuncionariosAsync_ShouldReturnAllFuncionarios()
        {
            var domainFuncionarios = new List<Funcionario>
            {
                new Funcionario { Id = 1, Nome = "Test 1", Cargo = "Dev", Departamento = "IT", DataContratacao = DateTime.Now },
                new Funcionario { Id = 2, Nome = "Test 2", Cargo = "Manager", Departamento = "HR", DataContratacao = DateTime.Now }
            };
            _mockFuncionarioRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(domainFuncionarios);

            var result = await _funcionarioService.GetAllFuncionariosAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, f => f.Id == 1);
            Assert.Contains(result, f => f.Id == 2);
        }

        [Fact]
        public async Task FilterFuncionariosAsync_ShouldReturnFilteredFuncionarios()
        {
            var domainFuncionarios = new List<Funcionario>
            {
                new Funcionario { Id = 1, Nome = "Test 1", Cargo = "Dev", Departamento = "IT", DataContratacao = DateTime.Now },
                new Funcionario { Id = 2, Nome = "Test 2", Cargo = "Manager", Departamento = "HR", DataContratacao = DateTime.Now },
                new Funcionario { Id = 3, Nome = "Test 3", Cargo = "Dev", Departamento = "UX", DataContratacao = DateTime.Now }
            };
            _mockFuncionarioRepository.Setup(r => r.FilterAsync("Dev", null)).ReturnsAsync(domainFuncionarios.Where(f => f.Cargo == "Dev"));

            var result = await _funcionarioService.FilterFuncionariosAsync("Dev", null);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.All(result, f => Assert.Equal("Dev", f.Cargo));
        }
    }
}