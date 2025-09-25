# Controle de Funcionários

Um sistema simples para gerenciar o cadastro, edição, exclusão e filtragem de funcionários, construído em C# com .NET e Windows Forms. Este projeto foi desenvolvido seguindo boas práticas de arquitetura (Domain-Driven Design simplificado), princípios SOLID e inclui testes unitários.

## 🚀 Funcionalidades

* **Cadastro de Funcionário:** Adicione novos funcionários com nome, cargo, departamento e data de contratação.
* **Edição de Funcionário:** Atualize os dados de funcionários existentes.
* **Exclusão de Funcionário:** Remova funcionários do sistema.
* **Listagem de Funcionários:** Visualize todos os funcionários cadastrados em uma tabela.
* **Filtragem:** Filtre funcionários por cargo e/ou departamento.

![Project](image.png)

## 🏗️ Arquitetura do Projeto

O projeto é dividido em múltiplas camadas para separar as responsabilidades e aderir aos princípios SOLID, facilitando a manutenção e a escalabilidade.

* **ControleFuncionarios.Domain:**
  * Contém as entidades de negócio (`Funcionario`) e as interfaces dos repositórios (`IFuncionarioRepository`).
  * Representa o coração do sistema, independente de qualquer tecnologia de acesso a dados ou interface.

* **ControleFuncionarios.Application:**
  * Contém a lógica de negócio principal (serviços de aplicação como `FuncionarioService`) e os DTOs (Data Transfer Objects) para comunicação entre as camadas.
  * Depende da camada `Domain`.

* **ControleFuncionarios.Infrastructure:**
  * Contém as implementações concretas das interfaces de repositório definidas no `Domain`.
  * Atualmente, utiliza uma implementação em memória (`FuncionarioRepositoryInMemory`) para facilitar o desenvolvimento e os testes. Pode ser expandida para usar Entity Framework Core para um banco de dados real (SQL Server, SQLite, etc.).
  * Depende da camada `Domain`.

* **ControleFuncionarios.GUI:**
  * Apresenta a interface gráfica do usuário (Windows Forms).
  * Consome os serviços da camada `Application`.
  * Configura a Injeção de Dependência para montar o grafo de objetos da aplicação.

* **ControleFuncionarios.Tests:**
  * Contém os testes unitários para a camada `Application` (e potencialmente outras camadas).
  * Utiliza xUnit como framework de testes e Moq para criar mocks das dependências.

```text
ControleFuncionarios/
├── .git/
├── .gitignore
├── ControleFuncionarios.sln
├── ControleFuncionarios.Domain/         # Entidades e Interfaces
│   ├── Entities/
│   │   └── Funcionario.cs
│   └── Interfaces/
│       └── IFuncionarioRepository.cs
├── ControleFuncionarios.Application/     # Lógica de Negócio e DTOs
│   ├── DTOs/
│   │   ├── FuncionarioDto.cs
│   │   ├── CreateFuncionarioDto.cs
│   │   └── UpdateFuncionarioDto.cs
│   ├── Interfaces/
│   │   └── IFuncionarioService.cs
│   └── Services/
│       └── FuncionarioService.cs
├── ControleFuncionarios.Infrastructure/  # Implementação de Repositórios
│   └── Repositories/
│       └── FuncionarioRepositoryInMemory.cs
├── ControleFuncionarios.GUI/             # Interface Gráfica (Windows Forms)
│   ├── Program.cs
│   ├── FormMain.cs
│   └── FormFuncionarioDetail.cs
├── ControleFuncionarios.Tests/           # Testes Unitários (xUnit)
│   └── Application/
│       └── FuncionarioServiceTests.cs
└── README.md
```

## 🛠️ Tecnologias Utilizadas

* C#
* .NET 8.0 (ou versão compatível)
* Windows Forms (para a GUI)
* Git (controle de versão)
* xUnit.net (framework de testes unitários)
* Moq (framework de mocking para testes)
* `Microsoft.Extensions.DependencyInjection` (para Injeção de Dependência)

## ⚙️ Configuração e Execução

### Pré-requisitos

* .NET SDK 8.0 (ou versão compatível)
* Visual Studio Code (com a extensão C#) ou Visual Studio.

### Passos para Rodar a Aplicação

1. **Clone o repositório**


2. **Restaure as dependências NuGet:**

    ```bash
    dotnet restore
    ```

3. **Compile o projeto:**

    ```bash
    dotnet build
    ```

4. **Execute a aplicação GUI:**

    ```bash
    dotnet run --project ControleFuncionarios.GUI/ControleFuncionarios.GUI.csproj
    ```

### Executando os Testes

Para executar os testes unitários, navegue até a raiz do projeto e use o comando:

```bash
dotnet test
```

## 📝 Boas Práticas e SOLID

Este projeto se esforça para seguir as seguintes boas práticas e princípios SOLID:

* **Single Responsibility Principle (SRP):** Cada classe e módulo tem uma única responsabilidade.
* **Open/Closed Principle (OCP):** Entidades de software (classes, módulos, funções, etc.) devem ser abertas para extensão, mas fechadas para modificação. (Ex: Nova implementação de repositório não altera o serviço).
* **Liskov Substitution Principle (LSP):** Objetos em um programa devem ser substituíveis por instâncias de seus subtipos sem alterar a correção do programa. (Aplicado ao usar interfaces).
* **Interface Segregation Principle (ISP):** Clientes não devem ser forçados a depender de interfaces que não usam. (Ex: Interfaces de repositório e serviço são específicas).
* **Dependency Inversion Principle (DIP):** Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender de abstrações. Abstrações não devem depender de detalhes. Detalhes devem depender de abstrações. (Ex: `FuncionarioService` depende de `IFuncionarioRepository`, não de `FuncionarioRepositoryInMemory`).
* **Injeção de Dependência (DI):** Usada para gerenciar as dependências entre as classes, promovendo o acoplamento fraco.
* **Separation of Concerns (SoC):** Cada camada tem uma preocupação específica (domínio, lógica de negócio, acesso a dados, UI).
* **Nomeclatura Clara e Consistente:** Nomes de variáveis, métodos e classes são escolhidos para serem autoexplicativos.
* **Comentários:** Trechos de código complexos ou importantes são acompanhados de comentários explicativos.
* **Assincronicidade (async/await):** Utilizada em operações de I/O (como acesso a dados) para manter a UI responsiva.
