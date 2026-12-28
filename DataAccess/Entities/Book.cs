namespace Library.API.DataAccess.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Isbn { get; set; } = null!;
    public decimal Price { get; set; }
    public BookStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public BookDetail? Detail { get; set; }
    public List<Genre> Genres { get; set; } = [];
    public List<Loan> Loans { get; set; } = [];
}

public enum BookStatus
{
    Available,
    OnLoan,
    Lost
}