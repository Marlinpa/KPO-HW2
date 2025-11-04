using lib_bigHW1;
using lib_bigHW1.Menu;
using lib_bigHW1.Repositories;
using lib_bigHW1.Models;
using lib_bigHW1.Facades;
using Microsoft.Extensions.DependencyInjection;
using lib_bigHW1.Export;
using lib_bigHW1.Validators;
using lib_bigHW1.Import;
using lib_bigHW1.Factories;

namespace kpo_bigHW1
{
    class main_kpo_bigHW1
    {
        static void Main(string[] args)
        {
            try
            {
                // Настройка DI-контейнера
                var serviceCollection = new ServiceCollection();
                ConfigureServices(serviceCollection);

                // Создание провайдера сервисов
                var serviceProvider = serviceCollection.BuildServiceProvider();

                // Получение экземпляра MenuRenderer
                var menuRenderer = serviceProvider.GetRequiredService<MenuRenderer>();

                // Запуск рендера меню
                menuRenderer.Render();
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleGeneralException(ex);
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Регистрация репозиториев
            services.AddSingleton<IBankAccountRepository, BankAccountRepository>();
            services.AddSingleton<ICategoryRepository, CategoryRepository>();
            services.AddSingleton<IOperationRepository, OperationRepository>();

            // Регистрация валидатора
            services.AddSingleton<PathValidator>(provider => new PathValidator("json", "yaml", "csv"));

            // Регистрация фабрики импортеров
            services.AddSingleton<IDataImporterFactory, DataImporterFactory>();

            // Регистрация фасадов
            services.AddSingleton<IBankAccountFacade, BankAccountFacade>();
            services.AddSingleton<ICategoryFacade, CategoryFacade>();
            services.AddSingleton<IOperationFacade, OperationFacade>();
            services.AddSingleton<IAnalyticsFacade, AnalyticsFacade>();
            services.AddSingleton<IDataExporterVisitor, JsonDataExporterVisitor>();
            services.AddSingleton<DataExporter>();

            // Регистрация действий меню
            services.AddTransient<IMenuAction, AddBankAccountAction>();
            services.AddTransient<IMenuAction, AddCategoryAction>();
            services.AddTransient<IMenuAction, AddOperationAction>();
            services.AddTransient<IMenuAction, AnalyticalAction>();
            services.AddTransient<IMenuAction, ViewBankAccountsAction>();
            services.AddTransient<IMenuAction, ExportDataAction>();
            services.AddTransient<IMenuAction, ImportDataAction>();

            // Регистрация MenuRenderer
            services.AddSingleton<MenuRenderer>();
        }
    }
}