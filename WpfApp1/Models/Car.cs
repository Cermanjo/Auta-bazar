namespace WpfApp1.Models
{
    public class Car
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public decimal Price { get; set; }

        public int Mileage { get; set; }

        public int Year { get; set; }

        public string FuelType { get; set; } = string.Empty;

        public string Transmission { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsSold { get; set; }
    }
}
