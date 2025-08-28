namespace LibiraryProject.ViewModels.Authors
{
    public class authorWithID
    {
            public int Id { get; set; }
            public string Name { get; set; } ="";
            public List<string> BookTitles { get; set; } = new();
            public int BookCount => BookTitles.Count;
    }
}
