using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfApp1.Data;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    /// <summary>
    /// ViewModel for managing the car inventory.
    /// Implements INotifyPropertyChanged for data binding support in the WPF UI.
    /// Handles CRUD operations (Create, Read, Update, Delete) for cars.
    /// </summary>
    public class CarsViewModel : INotifyPropertyChanged
    {
        private readonly CarDbContext _dbContext;
        private ObservableCollection<Car> _cars;
        private Car? _selectedCar;
        private string _carName = string.Empty;
        private decimal _carPrice;
        private int _carMileage;
        private bool _isLoading;
        private string _statusMessage = string.Empty;

        /// <summary>
        /// Occurs when a property value changes.
        /// Used by WPF data binding system to update UI automatically.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets or sets the collection of cars displayed in the UI (DataGrid).
        /// </summary>
        public ObservableCollection<Car> Cars
        {
            get => _cars;
            set => SetProperty(ref _cars, value);
        }

        /// <summary>
        /// Gets or sets the currently selected car in the DataGrid.
        /// </summary>
        public Car? SelectedCar
        {
            get => _selectedCar;
            set
            {
                if (SetProperty(ref _selectedCar, value))
                {
                    // When a car is selected, populate the edit fields
                    if (value != null)
                    {
                        CarName = value.Name;
                        CarPrice = value.Price;
                        CarMileage = value.Mileage;
                    }
                    else
                    {
                        ClearInputFields();
                    }

                    NotifyCommandStatesChanged();
                }
            }
        }

        /// <summary>
        /// Gets or sets the name input field value for adding/editing a car.
        /// </summary>
        public string CarName
        {
            get => _carName;
            set
            {
                if (SetProperty(ref _carName, value))
                    NotifyCommandStatesChanged();
            }
        }

        /// <summary>
        /// Gets or sets the price input field value for adding/editing a car.
        /// </summary>
        public decimal CarPrice
        {
            get => _carPrice;
            set
            {
                if (SetProperty(ref _carPrice, value))
                    NotifyCommandStatesChanged();
            }
        }

        /// <summary>
        /// Gets or sets the mileage input field value for adding/editing a car.
        /// </summary>
        public int CarMileage
        {
            get => _carMileage;
            set
            {
                if (SetProperty(ref _carMileage, value))
                    NotifyCommandStatesChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the application is currently loading data.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                    NotifyCommandStatesChanged();
            }
        }

        /// <summary>
        /// Gets or sets the status message displayed to the user.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        /// <summary>
        /// Gets the command for adding a new car to the inventory.
        /// </summary>
        public ICommand AddCarCommand { get; }

        /// <summary>
        /// Gets the command for updating the selected car.
        /// </summary>
        public ICommand UpdateCarCommand { get; }

        /// <summary>
        /// Gets the command for deleting the selected car.
        /// </summary>
        public ICommand DeleteCarCommand { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CarsViewModel"/> class.
        /// </summary>
        /// <param name="dbContext">The Entity Framework DbContext for database access.</param>
        public CarsViewModel(CarDbContext dbContext)
        {
            _dbContext = dbContext;
            _cars = new ObservableCollection<Car>();

            // Initialize relay commands with their methods
            AddCarCommand = new RelayCommand(_ => AddCar(), _ => CanAddCar());
            UpdateCarCommand = new RelayCommand(_ => UpdateCar(), _ => CanUpdateCar());
            DeleteCarCommand = new RelayCommand(_ => DeleteCar(), _ => CanDeleteCar());

            // Load cars from database on initialization
            LoadCars();
        }

        /// <summary>
        /// Loads all cars from the database and populates the Cars collection.
        /// </summary>
        public void LoadCars()
        {
            try
            {
                IsLoading = true;
                var cars = _dbContext.Cars.ToList();
                Cars.Clear();
                foreach (var car in cars)
                {
                    Cars.Add(car);
                }
                StatusMessage = $"Zavedeno {cars.Count} vozů.";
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

        /// <summary>
        /// Adds a new car to the database if all required fields are filled.
        /// </summary>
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
                    Mileage = CarMileage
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

        /// <summary>
        /// Updates the selected car with new values if one is selected.
        /// </summary>
        private void UpdateCar()
        {
            if (!CanUpdateCar() || SelectedCar == null)
                return;

            try
            {
                SelectedCar.Name = CarName.Trim();
                SelectedCar.Price = CarPrice;
                SelectedCar.Mileage = CarMileage;

                _dbContext.Cars.Update(SelectedCar);
                _dbContext.SaveChanges();

                // Refresh the DataGrid to reflect changes
                int index = Cars.IndexOf(SelectedCar);
                Cars[index] = SelectedCar;

                StatusMessage = "Vůz úspěšně aktualizován.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Chyba při aktualizaci vozů: {ex.Message}";
            }
        }

        /// <summary>
        /// Deletes the selected car from the database and the UI collection.
        /// </summary>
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

        /// <summary>
        /// Determines whether a car can be added based on input validation.
        /// </summary>
        /// <returns>True if all required fields are populated; otherwise, false.</returns>
        private bool CanAddCar() => !IsLoading && !string.IsNullOrWhiteSpace(CarName) && CarPrice > 0 && CarMileage >= 0;

        /// <summary>
        /// Determines whether the selected car can be updated.
        /// </summary>
        /// <returns>True if a car is selected and all required fields are populated; otherwise, false.</returns>
        private bool CanUpdateCar() => !IsLoading && SelectedCar != null && !string.IsNullOrWhiteSpace(CarName) && CarPrice > 0 && CarMileage >= 0;

        /// <summary>
        /// Determines whether the selected car can be deleted.
        /// </summary>
        /// <returns>True if a car is selected; otherwise, false.</returns>
        private bool CanDeleteCar() => !IsLoading && SelectedCar != null;

        private void NotifyCommandStatesChanged()
        {
            (AddCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (UpdateCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteCarCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        /// <summary>
        /// Clears all input fields to their default values.
        /// </summary>
        private void ClearInputFields()
        {
            CarName = string.Empty;
            CarPrice = 0;
            CarMileage = 0;
        }

        /// <summary>
        /// Sets the property value and raises PropertyChanged if the value has changed.
        /// This is a helper method commonly used in MVVM implementations.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="field">A reference to the backing field.</param>
        /// <param name="value">The new value to set.</param>
        /// <param name="propertyName">The name of the property (auto-filled by the compiler).</param>
        /// <returns>True if the value changed; otherwise, false.</returns>
        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Raises the PropertyChanged event for the specified property.
        /// This notifies the WPF UI to update the bound control.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// A simple implementation of ICommand for binding command methods to UI buttons.
    /// This relay command pattern allows commands to be executed with parameter binding.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool> _canExecute;

        /// <summary>
        /// Occurs when the command's execute ability has changed.
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="RelayCommand"/> class.
        /// </summary>
        /// <param name="execute">The action to execute when the command is invoked.</param>
        /// <param name="canExecute">A function to determine whether the command can be executed.</param>
        public RelayCommand(Action<object?> execute, Func<object?, bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Determines whether the command can be executed in its current state.
        /// </summary>
        /// <param name="parameter">Data used by the command (unused in this implementation).</param>
        /// <returns>True if the command can be executed; otherwise, false.</returns>
        public bool CanExecute(object? parameter) => _canExecute(parameter);

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Executes the command.
        /// </summary>
        /// <param name="parameter">Data used by the command (unused in this implementation).</param>
        public void Execute(object? parameter) => _execute(parameter);
    }
}
