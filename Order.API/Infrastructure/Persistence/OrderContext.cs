using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Order.API.Domain.AggregatesModel.OrderAggregate;
using Order.API.Infrastructure.Idempotency;
using Order.API.Infrastructure.Outbox;
using Order.API.Sagas;
using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;

namespace Order.API.Infrastructure.Persistence;

public class OrderContext : DbContext
{
    public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderSagaState> SagaStates => Set<OrderSagaState>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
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

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.HasKey(o => o.Id);
            b.Property(o => o.Type).IsRequired();
            b.Property(o => o.Payload).IsRequired();
        });

        modelBuilder.Entity<IdempotencyRecord>(b =>
        {
            b.HasKey(r => r.Key);
            b.Property(r => r.Key).HasMaxLength(100);
        });
    }
}