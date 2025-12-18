using Microsoft.EntityFrameworkCore;
using OrdersService.Api.Models;

namespace OrdersService.Api.Data
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
            : base(options)
        {
        }

        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItems");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.UserId)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.ProductName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.UnitPrice)
                    .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(o => o.Id);

                entity.Property(o => o.UserId)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(o => o.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                entity.HasMany(o => o.Items)
                    .WithOne(i => i.Order!)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("OrderItems");
                entity.HasKey(i => i.Id);

                entity.Property(i => i.ProductName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(i => i.UnitPrice)
                    .HasColumnType("decimal(18,2)");
            });
        }
    }
}

