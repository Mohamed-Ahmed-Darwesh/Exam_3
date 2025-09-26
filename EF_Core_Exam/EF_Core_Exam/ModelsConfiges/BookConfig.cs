using EF_Core_Exam.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Exam.ModelsConfiges
{
    internal class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            //properties
            int currentYear = DateTime.Now.Year;
            builder
                .HasKey(b => b.Id);
            builder
                .Property(b => b.Title).HasColumnType("varchar(50)");
            builder
                .Property(b => b.Price).HasPrecision(6,2);
            builder.Property(b => b.PublicationYear)
                    .HasAnnotation("Range", (1950, currentYear));
            //relationships
            builder
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .IsRequired();
            builder
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .IsRequired();
        }
    }
}
