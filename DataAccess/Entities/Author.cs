namespace Library.API.DataAccess.Entities;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Country { get; set; }
    public List<Book> Books { get; set; } = [];
}