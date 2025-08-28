namespace LibiraryProject.Models
{
    public class CartItem
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public int Quantity { get; set; }
    }
}
