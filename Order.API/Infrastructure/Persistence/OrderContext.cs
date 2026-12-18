using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Sagas;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Infrastructure.Persistence;

public class OrderContext : DbContext
{
    public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderSagaState> SagaStates => Set<OrderSagaState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderEntity>(b =>
        {
            b.HasKey(o => o.Id);
            b.OwnsMany(o => o.Items, ib =>
            {
                ib.WithOwner().HasForeignKey("OrderId");
                ib.Property(i => i.Id).ValueGeneratedNever();
                //ib.Property(i => i.Total);
            });
        });

        modelBuilder.Entity<OrderSagaState>(b => b.HasKey(s => s.Id));
    }
}