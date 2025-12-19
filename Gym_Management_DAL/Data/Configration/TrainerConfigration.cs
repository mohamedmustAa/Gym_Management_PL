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
    internal class TrainerConfigration : GymUserConfigration<Trainer> ,IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreateAt).HasColumnName("HireDate")
    .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
