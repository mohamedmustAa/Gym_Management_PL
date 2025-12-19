using Gym_Management_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Context
{
    public class GymDbContext : DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymManagment;Trusted_Connection=true;TrustServerCertificate=true");
        //}
        public GymDbContext(DbContextOptions<GymDbContext> option) : base(option) { }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Member> Members {  get; set; }
        public DbSet<HealthRecord> HealthRecords {  get; set; }
        public DbSet<Trainer> Trainers {  get; set; }
        public DbSet<Plane> Planes {  get; set; }
        public DbSet<Category> Categories {  get; set; }
        public DbSet<Session> Sessions {  get; set; }
        public DbSet<MemberShip> MemberShips {  get; set; }
        public DbSet<MemberSession> MemberSessions {  get; set; }

    }
}
