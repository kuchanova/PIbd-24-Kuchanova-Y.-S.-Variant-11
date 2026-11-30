using Unity;
using Serilog;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LibraryApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Запуск приложения");

                using var loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.AddSerilog(Log.Logger, dispose: false);
                });

                ApplicationConfiguration.Initialize();

                using var container = ContainerConfig.Configure(loggerFactory);

                var mainForm = container.Resolve<MainForm>();

                Application.Run(mainForm);

                Log.Information("Завершение работы приложения");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Критическая ошибка приложения");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}