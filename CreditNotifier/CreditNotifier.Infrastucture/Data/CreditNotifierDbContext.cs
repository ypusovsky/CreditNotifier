using CreditNotifier.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditNotifier.Infrastucture.Data
{
    public class CreditNotifierDbContext(DbContextOptions<CreditNotifierDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<MessageTemplate> MessageTemplates => Set<MessageTemplate>();
        public DbSet<MessageHistory> MessageHistories => Set<MessageHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(customer =>
            {
                customer.Property(c => c.CreditNumber).HasMaxLength(32);
                customer.Property(c => c.Amount).HasColumnType("decimal(18,2)");
                customer.HasIndex(c => c.CreditNumber).IsUnique();
            });

            modelBuilder.Entity<MessageTemplate>(template =>
            {
                template.Property(t => t.Type).HasConversion<string>().HasMaxLength(32);
                template.Property(t => t.Language).HasConversion<string>().HasMaxLength(8);
                template.HasIndex(t => new { t.Type, t.Language }).IsUnique();
            });

            modelBuilder.Entity<MessageHistory>(history =>
            {
                history.HasOne<Customer>()
                    .WithMany()
                    .HasForeignKey(h => h.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                history.HasOne<MessageTemplate>()
                    .WithMany()
                    .HasForeignKey(h => h.MessageTemplateId)
                    .OnDelete(DeleteBehavior.Restrict);

                history.HasIndex(h => new { h.CustomerId, h.RequestedAt });
            });
        }
    }
}
