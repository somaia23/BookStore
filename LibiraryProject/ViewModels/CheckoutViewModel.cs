using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.ViewModels
{
    public class CheckoutViewModel
    {
        [Required] public string CustomerName { get; set; }
        [EmailAddress] public string Email { get; set; }
        [Required] public string Phone { get; set; }
        [Required] public string Address { get; set; }
        [Required] public string PaymentMethod { get; set; } = "Cash";

        public List<CartLine> CartLines { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class CartLine
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => Price * Quantity;
    }
}
