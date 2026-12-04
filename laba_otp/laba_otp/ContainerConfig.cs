using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using otp_lab_25;
using Serilog;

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
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=otp_lab_25;Username=postgres;Password=ваш_пароль");

        _container.RegisterType<DataContext>(
            new TransientLifetimeManager(),
            new InjectionFactory(_ => new DataContext(optionsBuilder.Options)));

        // --- 2. Логгер (Serilog -> Microsoft.Extensions.Logging) ---
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        var loggerFactory = LoggerFactory.Create(b => b.AddSerilog(Log.Logger, false));
        _container.RegisterInstance<ILoggerFactory>(loggerFactory);
        _container.RegisterType(typeof(ILogger<>), typeof(Logger<>), new TransientLifetimeManager());

        // --- 3. Репозитории (реальные, Transient) ---
        _container.RegisterType<ICategoryRepository, CategoryRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<ISupplierRepository, SupplierRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<IProductRepository, ProductRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<IProductBatchRepository, ProductBatchRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<ISaleRepository, SaleRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<IReplenishmentRequestRepository, ReplenishmentRequestRepositoryStub>(new TransientLifetimeManager());
        _container.RegisterType<ISaleItemRepository, SaleItemRepositoryStub>(new TransientLifetimeManager());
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