using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    /// <summary>
    /// Entity Framework DbContext for managing car inventory data.
    /// Configures SQLite database connection and defines the Cars table mapping.
    /// </summary>
    public class CarDbContext : DbContext
    {
        /// <summary>
        /// Gets or sets the DbSet for cars in the database.
        /// </summary>
        public DbSet<Car> Cars { get; set; } = null!;

        /// <summary>
        /// Initializes a new instance of the <see cref="CarDbContext"/> class with specified options.
        /// </summary>
        /// <param name="options">The context options containing database connection configuration.</param>
        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Configures the model mappings and database schema.
        /// Defines constraints and configurations for the Cars table.
        /// </summary>
        /// <param name="modelBuilder">The model builder used to configure the entity mappings.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Car entity
            modelBuilder.Entity<Car>(entity =>
            {
                // Primary key
                entity.HasKey(e => e.Id);

                // Name property configuration - required field with max length
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(500);

                // Price property configuration - decimal with 2 decimal places
                entity.Property(e => e.Price)
                    .HasPrecision(10, 2);

                // Mileage property configuration
                entity.Property(e => e.Mileage)
                    .IsRequired();
            });
        }
    }
}
