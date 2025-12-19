using Gym_Management_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Data.Configration
{
    public class MemberSessionConfigration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.Property(x => x.CreateAt).HasColumnName("Booking")
                .HasDefaultValueSql("GETDATE()");
            builder.HasKey(X => new
            {
                X.MemberId,
                X.SessionId,
            });
        }
    }
}
