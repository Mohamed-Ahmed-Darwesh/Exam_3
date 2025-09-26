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
    internal class LoanConfig : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            //properties
            builder.HasKey(l => l.Id);
            builder.Property(l => l.LoanDate).HasDefaultValueSql("GETDATE()");
            builder.Property(l => l.Status).HasConversion<string>();
            //relationships
            builder
                .HasOne(l => l.Fine)
                .WithOne(f => f.Loan)
                .HasForeignKey<Fine>(f => f.LoanId)
                .IsRequired(false);
        }
    }
}
