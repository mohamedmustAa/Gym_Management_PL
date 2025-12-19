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
    public class MemberShipConfigration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x => x.CreateAt).HasColumnName("StartDate")
                .HasDefaultValueSql("GETDATE()");
            builder.HasKey(X => new
            {
                X.MemberId,
                X.PlaneId
            });
            builder.Ignore(X => X.Id);
        }
    }
}
