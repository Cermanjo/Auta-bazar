using Microsoft.EntityFrameworkCore;
using System.Windows;
using WpfApp1.Data;
using WpfApp1.ViewModels;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private CarDbContext? _dbContext;

        public MainWindow()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            try
            {
                var options = new DbContextOptionsBuilder<CarDbContext>()
                    .UseSqlite("Data Source=car_bazar.db")
                    .Options;

                _dbContext = new CarDbContext(options);
                _dbContext.Database.EnsureCreated();
                _dbContext.EnsureSchemaUpdates();
                _dbContext.SeedInitialData();
                DataContext = new CarsViewModel(_dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chyba při inicializaci aplikace: {ex.Message}", "Inicializační chyba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _dbContext?.Dispose();
        }
    }
}