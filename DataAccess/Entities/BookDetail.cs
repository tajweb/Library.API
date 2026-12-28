namespace Library.API.DataAccess.Entities;

public class BookDetail
{
    public int Id { get; set; }
    public int Pages { get; set; }
    public string? Description { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
}