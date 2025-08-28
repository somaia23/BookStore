namespace LibiraryProject.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int PublishedYear { get; set; }
        public decimal Price { get; set; } = 0;
        public int StockQuantity { get; set; }

        // FK -> Author
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
        // Many-to-Many with Category via BookCategory
        public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
       
    }
}
