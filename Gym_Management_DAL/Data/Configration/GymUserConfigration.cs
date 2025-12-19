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
    internal class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUserValidEmailCheck", "Email like '_%@_%._%'");
                t.HasCheckConstraint("GymUserValidPhoneCheck", "Phone like '01%' and phone not like '%[^0-9]%'");

            });
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x=>x.Phone).IsUnique();
            builder.OwnsOne(x => x.Address, addressBilder =>
            {
                addressBilder.Property(x => x.Street).HasColumnType("varchar").HasMaxLength(30);
                addressBilder.Property(x => x.City).HasColumnType("varchar").HasMaxLength(30);
                addressBilder.Property(x => x.BuildingNumber).HasColumnType("varchar");

            });
        
        
        }
    }
}
