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
    internal class AuthorConfig : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            //properties
            builder
                .HasKey(a => a.Id);
            builder
                .Property(a => a.FirstName).HasColumnType("varchar(20)");
            builder
                .Property(a => a.LastName).HasColumnType("varchar(20)");
        }
    }
}
