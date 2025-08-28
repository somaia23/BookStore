
namespace LibiraryProject.ViewModels.Books
{
    public class BookWithIDViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int PublishedYear { get; set; }
        public string? AuthorName { get; set; }

        // Extra for error handling
        public string? ErrorMessage { get; set; }
        public string PageTitle { get; set; } = "";
    }
}
