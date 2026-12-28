using Library.API.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.DataAccess;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookDetail> BookDetails { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Loan> Loans { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(Program).Assembly);
        
        modelBuilder.Entity<Member>()
            .UseTphMappingStrategy();
    }
}