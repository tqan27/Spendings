using Microsoft.EntityFrameworkCore;
using Spendings.Domain.Entities;

namespace Spendings.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SpendingsTransaction> Transactions { get; set; }
        public DbSet<SpendingsCategory> Categories { get; set; }
        public DbSet<SpendingsAccount> Accounts { get; set; }
        public DbSet<SpendingsTransfer> Transfers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure SpendingsTransfer relationships
            modelBuilder.Entity<SpendingsTransfer>()
                .HasOne(t => t.FromAccount)
                .WithMany(a => a.OutgoingTransfers)
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpendingsTransfer>()
                .HasOne(t => t.ToAccount)
                .WithMany(a => a.IncomingTransfers)
                .HasForeignKey(t => t.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
