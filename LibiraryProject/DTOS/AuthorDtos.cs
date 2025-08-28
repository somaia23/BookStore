namespace LibiraryProject.DTOs
{
    public record AuthorDto(int Id, string Name, int BooksCount);
    public record CreateAuthorDto(string Name);
}