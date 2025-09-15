using Microsoft.EntityFrameworkCore;
using Order.Core.Entities;

namespace Order.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Core.Entities.Order> Orders => Set<Core.Entities.Order>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(builder =>
            {
                builder.HasKey(c => c.Id);
                builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
                builder.Property(c => c.Email).IsRequired();
                builder.HasIndex(c => c.Email).IsUnique();
                builder.HasMany(c => c.Orders)
                       .WithOne(o => o.Customer!)
                       .HasForeignKey(o => o.CustomerId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Order.Core.Entities.Order>(builder =>
            {
                builder.HasKey(o => o.Id);
                builder.Property(o => o.TotalAmount).IsRequired().HasColumnType("decimal(18,2)");
                builder.Property(o => o.OrderDate).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
