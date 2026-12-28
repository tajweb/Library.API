using Library.API.DataAccess.Entities;

namespace Library.API.DTOs;

public class UpdateBookDto
{
    public string Title { get; set; } = null!;
    public string Isbn { get; set; } = null!;
    public decimal Price { get; set; }
    public BookStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AuthorId { get; set; }
}