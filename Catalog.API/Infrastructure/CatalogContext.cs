using Catalog.API.Domain.AggregatesModel.CatalogAggregate;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Infrastructure
{
    public class CatalogContext : DbContext
    {
        public CatalogContext(DbContextOptions<CatalogContext> options) : base(options)
        {
        }
        public DbSet<CatalogItem> CatalogItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // تنظیم دقت (Precision) برای فیلد قیمت
            modelBuilder.Entity<CatalogItem>()
                .Property(x => x.Price)
                .HasPrecision(18, 2); // 18 رقم کلی، 2 رقم اعشار

            base.OnModelCreating(modelBuilder);
        }
    }
}