using Microsoft.EntityFrameworkCore;
using MVC_App.Entities;
using System.Reflection;

namespace MVC_App.Context
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions <GymDbContext> options) : base (options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSets
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Session> Sessions { get; set; } 

        #endregion

    }
}
