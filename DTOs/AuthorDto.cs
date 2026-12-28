namespace Library.API.DTOs;

public record AuthorDto(
    int Id,
    string FullName,
    List<BookShortDto> Books
);