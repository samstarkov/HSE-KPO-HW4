using Microsoft.EntityFrameworkCore;
using PaymentService.Models;

namespace PaymentService.Data;

public class PaymentDataContext : DbContext
{
    public PaymentDataContext(DbContextOptions<PaymentDataContext> options) : base(options) { }

    public DbSet<Account> AccountRecords { get; set; }

    public DbSet<OutgoingEvent> OutgoingMessages { get; set; }

    public DbSet<IncomingEvent> IncomingMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("accounts_storage");

        builder.Entity<Account>(entity =>
        {
            entity.ToTable("accounts");
            entity.HasKey(e => e.ClientIdentifier);
            entity.Property(e => e.ClientIdentifier)
                .HasColumnName("account_id")
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Balance)
                .HasColumnName("balance")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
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

        builder.Entity<IncomingEvent>(entity =>
        {
            entity.ToTable("inbox_messages");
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

            entity.Property(e => e.ReceivedOnUtc)
                .HasColumnName("occured_on")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(e => e.Processed)
                .HasColumnName("processed");

            entity.Property(e => e.ProcessedOnUtc)
                .HasColumnName("processed_on");
        });
    }
}