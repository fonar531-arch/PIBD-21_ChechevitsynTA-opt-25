using Microsoft.EntityFrameworkCore;

namespace otp_lab_25
{
    public class DataContext : DbContext
    {
        // DbSet<T> сообщает EF Core, что эта сущность должна быть таблицей в БД
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBatch> ProductBatches { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<ReplenishmentRequest> ReplenishmentRequests { get; set; }

        // Конструктор для DI (см. Шаг 5)
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        // Конструктор без параметров — для миграций или ручного создания
        public DataContext() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=otp_lab_25;Username=postgres;Password=postgres");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Category (1) ---> (N) Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)          // У Product есть одна Category
                .WithMany(p => p.Products)        // У Category много Products
                .HasForeignKey(p => p.CategoryId) // Внешний ключ в Product
                .OnDelete(DeleteBehavior.Restrict); // Нельзя удалить категорию, если в ней есть товары
            modelBuilder.Entity<ProductBatch>().HasOne(p => p.Supplier).WithMany(p => p.Batches).HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductBatch>().HasOne(p => p.Product).WithMany(p => p.Batches).HasForeignKey(p => p.ProductId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ReplenishmentRequest>().HasOne(p => p.Product).WithMany(p => p.Requests).HasForeignKey(p => p.ProductId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SaleItem>().HasOne(p => p.Sale).WithMany(p => p.Items).HasForeignKey(p => p.SaleId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SaleItem>().HasOne(si => si.ProductBatch).WithMany(pb => pb.SaleItems).HasForeignKey(si => si.ProductBatchId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<ProductBatch>().Property(pb => pb.PurchasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<SaleItem>().Property(si => si.UnitPrice).HasPrecision(18, 2);
        }
    }
}