using GYMManagementSystem.Entites;
using GYMManagementSystem.Entites.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GYMManagementSystem.Context
{
    public class GYM_DbContext : IdentityDbContext<ApplicationUser>
    {
        public GYM_DbContext(DbContextOptions<GYM_DbContext> options) : base(options)
        {
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // بشغل ال configurations اللي موجودة في ال assembly بتاعتي
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        #region Tables
        public DbSet<Session> sessions { get; set; }
        public DbSet<Member> members { get; set; }
        public DbSet<Trainer> trainers { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Plan> plans { get; set; }
        #endregion
    }
}
