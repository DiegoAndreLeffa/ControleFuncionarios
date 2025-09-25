using ControleFuncionarios.Application.Interfaces;
using ControleFuncionarios.Application.Services;
using ControleFuncionarios.Domain.Interfaces;
using ControleFuncionarios.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace ControleFuncionarios.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            var serviceProvider = ConfigureServices();

			System.Windows.Forms.Application.Run(serviceProvider.GetRequiredService<FormMain>());
        }

        private static IServiceProvider ConfigureServices()
        {
            IServiceCollection services = new ServiceCollection();

            services.AddSingleton<IFuncionarioRepository, FuncionarioRepositoryInMemory>();

            services.AddSingleton<IFuncionarioService, FuncionarioService>();

            services.AddTransient<FormMain>();

            return services.BuildServiceProvider();
        }
    }
}