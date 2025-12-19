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
    internal class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCapacityCheck", " Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
            });
            builder.HasOne(e => e.SessionCategory).WithMany(x => x.Sessions).HasForeignKey(e => e.CategoryId);
            builder.HasOne(E => E.SessionTrainer).WithMany(D => D.TrainerSessions).HasForeignKey(E => E.TrainerId);
        }
    }
}
