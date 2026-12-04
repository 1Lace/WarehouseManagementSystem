using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Warehouse.Infrastructure.Data;

namespace Warehouse.Desktop
{
    public partial class App : System.Windows.Application
    {
        public static IConfiguration Configuration { get; private set; } = null!;
        public static ServiceProvider ServiceProvider { get; private set; } = null!;

        public App()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();

            services.AddDbContext<WarehouseDbContext>(options =>
                options.UseMySql(
                    Configuration.GetConnectionString("WarehouseDatabase"),
                    new MySqlServerVersion(new Version(8, 0, 0))
                )
            );

            ServiceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var scope = ServiceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();

                if (!dbContext.Database.CanConnect())
                {
                    MessageBox.Show(
                        "Не удалось подключиться к базе данных. Проверьте настройки подключения.",
                        "Ошибка подключения",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );

                    // Завершаем приложение, так как без базы работать нельзя
                    Shutdown();
                }
            }
        }
    }
}
