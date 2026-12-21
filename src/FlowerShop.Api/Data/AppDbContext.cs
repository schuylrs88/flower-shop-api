using System.Text.Json;
using FlowerShop.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Bouquet> Bouquets => Set<Bouquet>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ActionHistory> ActionHistories => Set<ActionHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(e =>
        {
            e.ToTable("employee");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.LastName).HasColumnName("last_name");
            e.Property(x => x.FirstName).HasColumnName("first_name");
            e.Property(x => x.MiddleName).HasColumnName("middle_name");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.Role).HasColumnName("role");
            e.Property(x => x.Login).HasColumnName("login");
            e.Property(x => x.Password).HasColumnName("password");
            e.Property(x => x.FailedAttempts).HasColumnName("failed_attempts");
            e.Property(x => x.IsBlocked).HasColumnName("is_blocked");
        });

        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("client");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.LastName).HasColumnName("last_name");
            e.Property(x => x.FirstName).HasColumnName("first_name");
            e.Property(x => x.MiddleName).HasColumnName("middle_name");
            e.Property(x => x.Phone).HasColumnName("phone");
            e.Property(x => x.City).HasColumnName("city");
            e.Property(x => x.Street).HasColumnName("street");
            e.Property(x => x.House).HasColumnName("house");
            e.Property(x => x.Apartment).HasColumnName("apartment");
            e.Property(x => x.BonusBalance).HasColumnName("bonus_balance");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("product");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Category).HasColumnName("category");
            e.Property(x => x.Price).HasColumnName("price");
            e.Property(x => x.StockQty).HasColumnName("stock_qty");
            e.Property(x => x.MinStock).HasColumnName("min_stock");
            e.Property(x => x.ExpiryDate).HasColumnName("expiry_date");
        });

        modelBuilder.Entity<Bouquet>(e =>
        {
            e.ToTable("bouquet");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Price).HasColumnName("price");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.Composition)
                .HasColumnName("composition")
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrEmpty(v) ? null : JsonSerializer.Deserialize<List<CompositionItem>>(v, (JsonSerializerOptions?)null));
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("order");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.FloristId).HasColumnName("florist_id");
            e.Property(x => x.CourierId).HasColumnName("courier_id");
            e.Property(x => x.OrderType).HasColumnName("order_type");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.DeliveryAddress).HasColumnName("delivery_address");
            e.Property(x => x.TotalAmount).HasColumnName("total_amount");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at");
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
            e.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId);
            e.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.ToTable("order_item");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.UnitPrice).HasColumnName("unit_price");
            e.Property(x => x.OrderId).HasColumnName("order_id");
            e.Property(x => x.BouquetId).HasColumnName("bouquet_id");
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.HasOne(x => x.Bouquet).WithMany().HasForeignKey(x => x.BouquetId);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<ActionHistory>(e =>
        {
            e.ToTable("action_history");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.ActionType).HasColumnName("action_type");
            e.Property(x => x.TableName).HasColumnName("table_name");
            e.Property(x => x.RecordId).HasColumnName("record_id");
            e.Property(x => x.Details).HasColumnName("details");
            e.Property(x => x.ActionTime).HasColumnName("action_time");
            e.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
        });
    }
}