namespace WpfApp1.Models
{
    /// <summary>
    /// Represents a car in the second-hand car inventory system.
    /// This model is used for database persistence and data binding in the UI.
    /// </summary>
    public class Car
    {
        /// <summary>
        /// Unique identifier for the car (Primary Key).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Car brand and model name (e.g., "Toyota Corolla", "BMW 3 Series").
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Price of the car in CZK or USD.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Total kilometers driven by the car.
        /// </summary>
        public int Mileage { get; set; }
    }
}
