using Library.API.DataAccess;
using Library.API.DataAccess.Entities;
using Library.API.DTOs;
using Library.API.Legacy;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddRouting();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddDbContext<LegacyDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Default")
    ));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapPost("/books", async (
    CreateBookDto dto,
    AppDbContext db) =>
{
    var book = new Book
    {
        Title = dto.Title,
        Isbn = dto.Isbn,
        Price = dto.Price,
        Status = dto.Status,
        AuthorId = dto.AuthorId
    };

    db.Books.Add(book);

    await db.SaveChangesAsync();

    return Results.Created($"/books/{book.Id}", book);
});

app.MapPatch("/books/{id}/price", async (
    int id,
    decimal value,
    AppDbContext db) =>
{
    var book = await db.Books.FindAsync(id);

    if (book == null)
        return Results.NotFound();

    book.Price = value;

    Console.WriteLine(db.ChangeTracker.DebugView.LongView);

    await db.SaveChangesAsync();

    return Results.Ok(book);
});

app.MapPatch("/books/{id}/price-notracking", async (
    int id,
    decimal value,
    AppDbContext db) =>
{
    var book = await db.Books
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (book == null)
        return Results.NotFound();

    Console.WriteLine(db.Entry(book).State);

    book.Price = value;

    Console.WriteLine(db.Entry(book).State);

    await db.SaveChangesAsync();

    return Results.Ok(book);
});

app.MapPut("/books/{id}/update", async (
    int id,
    UpdateBookDto dto,
    AppDbContext db) =>
{
    var book = new Book
    {
        Id = id,
        Title = dto.Title,
        Isbn = dto.Isbn,
        Price = dto.Price,
        Status = dto.Status,
        CreatedAt = dto.CreatedAt,
        AuthorId = dto.AuthorId
    };

    db.Books.Update(book);

    await db.SaveChangesAsync();

    return Results.Ok(book);
});

app.MapPut("/books/{id}/setvalues", async (
    int id,
    UpdateBookDto dto,
    AppDbContext db) =>
{
    var book = await db.Books.FindAsync(id);

    if (book == null)
        return Results.NotFound();

    db.Entry(book).CurrentValues.SetValues(dto);

    await db.SaveChangesAsync();

    return Results.Ok(book);
});

app.MapGet("/authors/{id}", async (int id, AppDbContext db) =>
{
    var author = await db.Authors
        .Include(a => a.Books)
        .FirstOrDefaultAsync(a => a.Id == id);

    if (author == null)
        return Results.NotFound();

    var authorDto = new AuthorDto(
        author.Id,
        author.FullName,
        author.Books.Select(b => new BookShortDto(
            b.Id,
            b.Title,
            b.Price
        )).ToList()
    );

    return Results.Ok(authorDto);
});

app.Run();