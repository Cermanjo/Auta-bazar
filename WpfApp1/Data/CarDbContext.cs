using Microsoft.EntityFrameworkCore;
using System.Data;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    public class CarDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; } = null!;

        public DbSet<Sale> Sales { get; set; } = null!;

        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Price)
                    .HasPrecision(10, 2);

                entity.Property(e => e.FuelType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Transmission).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Color).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(2000).IsRequired();
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.Property(e => e.BuyerFirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.BuyerLastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.BuyerPhone).IsRequired().HasMaxLength(30);
                entity.Property(e => e.SoldPrice).HasPrecision(10, 2);
                entity.HasOne(e => e.Car)
                    .WithMany()
                    .HasForeignKey(e => e.CarId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        public void EnsureSchemaUpdates()
        {
            var connection = Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;
            if (shouldClose)
                connection.Open();

            try
            {
                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA table_info('Cars');";
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                        existingColumns.Add(reader.GetString(1));
                }

                var newColumns = new Dictionary<string, string>
                {
                    ["Year"] = "INTEGER NOT NULL DEFAULT 0",
                    ["FuelType"] = "TEXT NOT NULL DEFAULT ''",
                    ["Transmission"] = "TEXT NOT NULL DEFAULT ''",
                    ["Color"] = "TEXT NOT NULL DEFAULT ''",
                    ["Description"] = "TEXT NOT NULL DEFAULT ''",
                    ["IsSold"] = "INTEGER NOT NULL DEFAULT 0"
                };

                foreach (var column in newColumns)
                {
                    if (!existingColumns.Contains(column.Key))
                        Database.ExecuteSqlRaw($"ALTER TABLE \"Cars\" ADD COLUMN \"{column.Key}\" {column.Value};");
                }

                Database.ExecuteSqlRaw("""
                    CREATE TABLE IF NOT EXISTS "Sales" (
                        "Id" INTEGER NOT NULL CONSTRAINT "PK_Sales" PRIMARY KEY AUTOINCREMENT,
                        "CarId" INTEGER NOT NULL,
                        "BuyerFirstName" TEXT NOT NULL,
                        "BuyerLastName" TEXT NOT NULL,
                        "BuyerPhone" TEXT NOT NULL,
                        "SoldPrice" TEXT NOT NULL,
                        "SaleDate" TEXT NOT NULL,
                        CONSTRAINT "FK_Sales_Cars_CarId" FOREIGN KEY ("CarId") REFERENCES "Cars" ("Id") ON DELETE RESTRICT
                    );
                    """);
            }
            finally
            {
                if (shouldClose)
                    connection.Close();
            }
        }

        public void SeedInitialData()
        {
            if (Cars.Any())
                return;

            Cars.AddRange(
       );

            SaveChanges();
        }
    }
}
