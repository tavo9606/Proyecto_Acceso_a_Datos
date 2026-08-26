using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Author).HasMaxLength(150).IsRequired();
        builder.Property(b => b.Isbn).HasMaxLength(20).IsRequired();
        builder.Property(b => b.Genre).HasMaxLength(80).IsRequired();
        builder.Property(b => b.Description).HasMaxLength(2000);

        builder.HasIndex(b => b.Isbn).IsUnique();
        builder.HasIndex(b => b.Title);
        builder.HasIndex(b => b.Author);
        builder.HasIndex(b => b.Genre);
    }
}
