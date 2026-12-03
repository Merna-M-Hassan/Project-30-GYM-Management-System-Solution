using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Entities;
using System.Reflection;

namespace Project_30_GYM_Management_System.Contexts
{
    public class GymDbContext: DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =(localdb)\\MSSQLLocalDB; Database = GymDb; Trusted_Connection = true; TrustServerCertificate = true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DBSets
        public DbSet<Member> Members { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Session> Sessions { get; set; }

        public DbSet<Plan> Plans { get; set; }  

        public DbSet<Membership> Memberships { get; set; }
        #endregion
    }
}
