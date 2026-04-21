namespace SportShop.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public List<Product> Items { get; set; } = new List<Product>();
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Ожидает оплаты";
        public string CustomerName { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public Order()
        {
            OrderDate = DateTime.Now;
            Id = new Random().Next(10000, 99999);
        }
    }
}