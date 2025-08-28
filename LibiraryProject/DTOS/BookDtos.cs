namespace LibiraryProject.DTOs
{
    public record BookDto(int Id, string Title, int PublishedYear, decimal Price, int AuthorId);
    public record CreateBookDto(string Title, int PublishedYear, decimal Price, int AuthorId);
}