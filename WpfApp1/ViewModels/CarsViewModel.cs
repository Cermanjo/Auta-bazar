using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public class CarsViewModel : INotifyPropertyChanged
    {
        private readonly CarDbContext _dbContext;
        private Car? _selectedCar;
        private string _carName = string.Empty;
        private decimal _carPrice;
        private int _carMileage;
        private int _carYear;
        private string _fuelType = string.Empty;
        private string _transmission = string.Empty;
        private string _color = string.Empty;
        private string _description = string.Empty;
        private string _buyerFirstName = string.Empty;
        private string _buyerLastName = string.Empty;
        private string _buyerPhone = string.Empty;
        private decimal _soldPrice;
        private bool _isLoading;
        private string _statusMessage = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<Car> Cars { get; } = new();
        public ObservableCollection<Sale> Sales { get; } = new();

        public Car? SelectedCar
        {
            get => _selectedCar;
            set
            {
                if (SetProperty(ref _selectedCar, value))
                {
                    if (value != null)
                    {
                        CarName = value.Name;
                        CarPrice = value.Price;
                        CarMileage = value.Mileage;
                        CarYear = value.Year;
                        FuelType = value.FuelType;
                        Transmission = value.Transmission;
                        Color = value.Color;
                        Description = value.Description;
                        SoldPrice = value.Price;
                    }
                    else
                    {
                        ClearInputFields();
                    }

                    NotifyCommandStatesChanged();
                }
            }
        }

        public int CarYear { get => _carYear; set => SetProperty(ref _carYear, value); }
        public string FuelType { get => _fuelType; set => SetProperty(ref _fuelType, value); }
        public string Transmission { get => _transmission; set => SetProperty(ref _transmission, value); }
        public string Color { get => _color; set => SetProperty(ref _color, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public string BuyerFirstName { get => _buyerFirstName; set => SetProperty(ref _buyerFirstName, value, true); }
        public string BuyerLastName { get => _buyerLastName; set => SetProperty(ref _buyerLastName, value, true); }
        public string BuyerPhone { get => _buyerPhone; set => SetProperty(ref _buyerPhone, value, true); }
        public decimal SoldPrice { get => _soldPrice; set => SetProperty(ref _soldPrice, value, true); }

        public string CarName
        {
            get => _carName;
            set => SetProperty(ref _carName, value, true);
        }

        public decimal CarPrice
        {
            get => _carPrice;
            set => SetProperty(ref _carPrice, value, true);
        }

        public int CarMileage
        {
            get => _carMileage;
            set => SetProperty(ref _carMileage, value, true);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value, true);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCarCommand { get; }

        public ICommand UpdateCarCommand { get; }

        public ICommand DeleteCarCommand { get; }

        public ICommand SellCarCommand { get; }

        public CarsViewModel(CarDbContext dbContext)
        {
            _dbContext = dbContext;
            AddCarCommand = new RelayCommand(_ => AddCar(), _ => CanAddCar());
            UpdateCarCommand = new RelayCommand(_ => UpdateCar(), _ => CanUpdateCar());
            DeleteCarCommand = new RelayCommand(_ => DeleteCar(), _ => CanDeleteCar());
            SellCarCommand = new RelayCommand(_ => SellCar(), _ => CanSellCar());
            LoadCars();
        }

        public void LoadCars()
        {
            try
            {
                IsLoading = true;
                var cars = _dbContext.Cars.Where(car => !car.IsSold).ToList();
                Cars.Clear();
                foreach (var car in cars)
                {
                    Cars.Add(car);
                }
                StatusMessage = $"Zavedeno {cars.Count} vozů.";
                LoadSales();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při načítání vozů: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddCar()
        {
            if (!CanAddCar())
                return;

            try
            {
                var newCar = new Car
                {
                    Name = CarName.Trim(),
                    Price = CarPrice,
                    Mileage = CarMileage,
                    Year = CarYear,
                    FuelType = FuelType.Trim(),
                    Transmission = Transmission.Trim(),
                    Color = Color.Trim(),
                    Description = Description.Trim()
                };

                _dbContext.Cars.Add(newCar);
                _dbContext.SaveChanges();

                Cars.Add(newCar);
                ClearInputFields();
                StatusMessage = "Vůz úspěšně přidán.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při přidávání vozů: {ex.Message}";
            }
        }

        private void UpdateCar()
        {
            if (!CanUpdateCar() || SelectedCar == null)
                return;

            try
            {
                SelectedCar.Name = CarName.Trim();
                SelectedCar.Price = CarPrice;
                SelectedCar.Mileage = CarMileage;
                SelectedCar.Year = CarYear;
                SelectedCar.FuelType = FuelType.Trim();
                SelectedCar.Transmission = Transmission.Trim();
                SelectedCar.Color = Color.Trim();
                SelectedCar.Description = Description.Trim();

                _dbContext.Cars.Update(SelectedCar);
                _dbContext.SaveChanges();

                int index = Cars.IndexOf(SelectedCar);
                Cars[index] = SelectedCar;

                StatusMessage = "Vůz úspěšně aktualizován.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při aktualizaci vozů: {ex.Message}";
            }
        }

        private void SellCar()
        {
            if (!CanSellCar() || SelectedCar == null)
                return;

            try
            {
                var sale = new Sale
                {
                    Car = SelectedCar,
                    BuyerFirstName = BuyerFirstName.Trim(),
                    BuyerLastName = BuyerLastName.Trim(),
                    BuyerPhone = BuyerPhone.Trim(),
                    SoldPrice = SoldPrice,
                    SaleDate = DateTime.Now
                };

                SelectedCar.IsSold = true;
                _dbContext.Sales.Add(sale);
                _dbContext.SaveChanges();
                Cars.Remove(SelectedCar);
                Sales.Insert(0, sale);
                SelectedCar = null;
                BuyerFirstName = string.Empty;
                BuyerLastName = string.Empty;
                BuyerPhone = string.Empty;
                SoldPrice = 0;
                StatusMessage = "Prodej byl uložen včetně údajů kupujícího.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při ukládání prodeje: {ex.Message}";
            }
        }

        private void LoadSales()
        {
            Sales.Clear();
            foreach (var sale in _dbContext.Sales.Include(sale => sale.Car).OrderByDescending(sale => sale.SaleDate).ToList())
                Sales.Add(sale);
        }

        private void DeleteCar()
        {
            if (!CanDeleteCar() || SelectedCar == null)
                return;

            try
            {
                _dbContext.Cars.Remove(SelectedCar);
                _dbContext.SaveChanges();

                Cars.Remove(SelectedCar);
                ClearInputFields();
                StatusMessage = "Vůz úspěšně smazán.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při mazání vozů: {ex.Message}";
            }
        }

        private bool CanAddCar() => !IsLoading && HasValidCarInput;

        private bool CanUpdateCar() => !IsLoading && SelectedCar != null && HasValidCarInput;

        private bool HasValidCarInput => !string.IsNullOrWhiteSpace(CarName) && CarPrice > 0 && CarMileage >= 0;

        private bool CanDeleteCar() => !IsLoading && SelectedCar != null && !SelectedCar.IsSold;

        private bool CanSellCar() => !IsLoading && SelectedCar != null && !SelectedCar.IsSold
            && !string.IsNullOrWhiteSpace(BuyerFirstName)
            && !string.IsNullOrWhiteSpace(BuyerLastName)
            && !string.IsNullOrWhiteSpace(BuyerPhone)
            && SoldPrice > 0;

        private void NotifyCommandStatesChanged()
        {
            (AddCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (UpdateCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SellCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void ClearInputFields()
        {
            CarName = string.Empty;
            CarPrice = 0;
            CarMileage = 0;
            CarYear = 0;
            FuelType = string.Empty;
            Transmission = string.Empty;
            Color = string.Empty;
            Description = string.Empty;
        }

        private bool SetProperty<T>(ref T field, T value, bool notifyCommands = false, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            if (notifyCommands)
                NotifyCommandStatesChanged();
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool> _canExecute;

        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action<object?> execute, Func<object?, bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute(parameter);

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        public void Execute(object? parameter) => _execute(parameter);
    }
}
