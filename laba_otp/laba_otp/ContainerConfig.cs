using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using otp_lab_25;
using Serilog;
using System.Configuration;
using Unity;
using Unity.Injection;
using Unity.Lifetime;

public static class ContainerConfig
{
    private static IUnityContainer _container;

    public static IUnityContainer GetContainer()
    {
        if (_container != null) return _container;

        _container = new UnityContainer();

        // --- 1. DataContext ---
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(
            "Host=127.0.0.1;Port=5432;Database=otp_lab_25;Username=postgres;Password=postgres");
        var dataSource = dataSourceBuilder.Build();

        var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
        optionsBuilder.UseNpgsql(dataSource); // ИСПОЛЬЗУЕМ ИСТОЧНИК

        _container.RegisterType<DataContext>(
            new TransientLifetimeManager(),
            new InjectionFactory(_ => new DataContext(optionsBuilder.Options)));

        // --- 2. Логгер (Serilog -> Microsoft.Extensions.Logging) ---
        var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .Build();

        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

        var loggerFactory = LoggerFactory.Create(b => b.AddSerilog(Log.Logger, false));
        _container.RegisterInstance<ILoggerFactory>(loggerFactory);
        _container.RegisterType(typeof(ILogger<>), typeof(Logger<>), new TransientLifetimeManager());

        // --- 3. Репозитории (реальные, Transient) ---
        _container.RegisterType<ICategoryRepository, CategoryRepository>(new TransientLifetimeManager());
        _container.RegisterType<ISupplierRepository, SupplierRepository>(new TransientLifetimeManager());
        _container.RegisterType<IProductRepository, ProductRepository>(new TransientLifetimeManager());
        _container.RegisterType<IProductBatchRepository, ProductBatchRepository>(new TransientLifetimeManager());
        _container.RegisterType<ISaleRepository, SaleRepository>(new HierarchicalLifetimeManager());
        _container.RegisterType<ISaleItemRepository, SaleItemRepository>(new TransientLifetimeManager());
        _container.RegisterType<IReplenishmentRequestRepository, ReplenishmentRequestRepository>(new TransientLifetimeManager());
        // --- 4. Формы ---
        _container.RegisterType<MainForm>(new TransientLifetimeManager());
        _container.RegisterType<CategoryListForm>(new TransientLifetimeManager());
        _container.RegisterType<SupplierListForm>(new TransientLifetimeManager());
        _container.RegisterType<ProductListForm>(new TransientLifetimeManager());
        _container.RegisterType<ProductBatchForm>(new TransientLifetimeManager());
        _container.RegisterType<ReplenishmentRequestForm>(new TransientLifetimeManager());
        _container.RegisterType<SaleForm>(new TransientLifetimeManager());

        return _container;
    }
}