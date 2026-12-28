namespace Library.API.DTOs;

public record BookShortDto(
    int Id,
    string Title,
    decimal Price
);