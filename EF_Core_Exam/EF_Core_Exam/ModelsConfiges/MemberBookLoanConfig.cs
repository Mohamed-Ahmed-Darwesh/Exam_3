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
    internal class MemberBookLoansConfig : IEntityTypeConfiguration<MemberBookLoan>
    {
        public void Configure(EntityTypeBuilder<MemberBookLoan> builder)
        {
            //properties
            builder.HasKey(mbl => new { mbl.MemberId, mbl.LoanId, mbl.BookId });

            builder.Property(mbl => mbl.DueDate)
            .HasDefaultValueSql("DATEADD(DAY, 14, GETDATE())");

            //relationships
            builder
                .HasOne(mbl => mbl.Book)
                .WithMany(b => b.MemberBookLoans)
                .HasForeignKey(mbl => mbl.BookId)
                .IsRequired(false);
            builder
                .HasOne(mbl => mbl.Loan)
                .WithOne(b => b.MemberBookLoan)
                .HasForeignKey<MemberBookLoan>(mbl => mbl.LoanId)
                .IsRequired();
            builder
                .HasOne(mbl => mbl.Member)
                .WithMany(m => m.MemberBookLoans)
                .HasForeignKey(mbl => mbl.MemberId)
                .IsRequired(false);
        }
    }
}
