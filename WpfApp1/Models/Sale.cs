namespace WpfApp1.Models
{
    public class Sale
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public Car Car { get; set; } = null!;

        public string BuyerFirstName { get; set; } = string.Empty;

        public string BuyerLastName { get; set; } = string.Empty;

        public string BuyerPhone { get; set; } = string.Empty;

        public decimal SoldPrice { get; set; }

        public DateTime SaleDate { get; set; }
    }
}
