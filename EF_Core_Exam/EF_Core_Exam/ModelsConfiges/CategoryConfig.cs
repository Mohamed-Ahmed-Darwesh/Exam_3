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
    internal class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            //properties
            builder
                .HasKey(c => c.Id);
            builder
                .Property(c => c.Title).HasColumnType("varchar(50)");
            builder
                .Property(c => c.Description).HasColumnType("varchar(100)");
        }
    }
}
