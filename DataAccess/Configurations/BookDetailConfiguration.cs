using Library.API.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.API.DataAccess.Configurations;

public class BookDetailConfiguration: IEntityTypeConfiguration<BookDetail>
{
    public void Configure(EntityTypeBuilder<BookDetail> builder)
    {
        builder.Property(x => x.Description).HasMaxLength(2000);
        
        builder.HasOne(x => x.Book)
            .WithOne(x => x.Detail)
            .HasForeignKey<BookDetail>(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}