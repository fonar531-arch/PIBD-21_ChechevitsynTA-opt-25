using Microsoft.EntityFrameworkCore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace otp_lab_25
{
    public class DataContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBatch> ProductBatches { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<ReplenishmentRequest> ReplenishmentRequests { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DataContext() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
"Host = 127.0.0.1; Port = 5432; Database = otp_lab_25; Username = postgres; Password = postgres");
                    }
        
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(p => p.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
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