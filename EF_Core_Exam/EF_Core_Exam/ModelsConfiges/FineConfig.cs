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
    internal class FineConfig : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            //properties
            builder
                .HasKey(f => f.Id);
            builder.Property(f => f.Amount)
                .HasPrecision(6, 2);
            builder.Property(f => f.IssuedDate)
                .HasDefaultValueSql("GETDATE()");
            builder.Property(f => f.Status)
                .HasConversion<string>();
        }
    }
}
