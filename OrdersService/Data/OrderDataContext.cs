using Microsoft.EntityFrameworkCore;
using OrdersService.Models;

namespace OrdersService.Data;

public class OrderDataContext : DbContext
{
    public OrderDataContext(DbContextOptions<OrderDataContext> options) : base(options) { }

    public DbSet<Order> OrderRecords { get; set; }
    public DbSet<OutgoingEvent> OutgoingMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("orders_storage");

        builder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(e => e.OrderID);
            entity.Property(e => e.OrderID)
                .HasColumnName("order_id")
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.AccountID)
                .HasColumnName("account_id")
                .IsRequired();

            entity.Property(e => e.OrderName)
                .HasColumnName("order_name")
                .IsRequired();

            entity.Property(e => e.OrderStatus)
                .HasColumnName("order_status")
                .IsRequired();

            entity.Property(e => e.Price)
                .HasColumnName("price")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
        });

        builder.Entity<OutgoingEvent>(entity =>
        {
            entity.ToTable("outbox_messages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasColumnName("outbox_message_id")
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.EventType)
                .HasColumnName("event_type")
                .IsRequired();

            entity.Property(e => e.EventData)
                .HasColumnName("payload")
                .IsRequired();

            entity.Property(e => e.OccurredOnUtc)
                .HasColumnName("occured_on")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(e => e.ProcessedOnUtc)
                .HasColumnName("processed_on");
        });
    }
}