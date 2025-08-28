namespace LibiraryProject.Models
{
    public class Order
    {
        public int Id { get; set; }

        
        public string UserId { get; set; } // بدل int UserId


        public string CustomerName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string PaymentMethod { get; set; } = "Cash";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public Book Book { get; set; }

        // FK
        public int OrderId { get; set; }
        public Order Order { get; set; }
    }
}