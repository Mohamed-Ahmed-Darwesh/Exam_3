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
    internal class MemberConfig : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            //properties
            builder
                .HasKey(m => m.Id);
            builder
                .Property(m=> m.Name).HasColumnType("varchar(50)");
            builder
                .Property(m=> m.Email).HasColumnType("varchar(50)");
            builder
                .Property(m=> m.Address).HasColumnType("varchar(100)");
            builder
                .Property(m=> m.PhoneNumber).HasMaxLength(11);
            builder
                .Property(m=> m.MembershipDate).HasDefaultValueSql("GETDATE()");
            builder
                .Property(m=> m.Status).HasConversion<string>();





        }
    }
}
