using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WITS_TestApp.Model;

namespace WITS_TestApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<UsernameEntity> Usernames => Set<UsernameEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UsernameEntity>()
                .HasIndex(x => x.Username)
                .IsUnique();

            modelBuilder.Entity<UsernameEntity>()
                .HasIndex(x => x.AccountId)
                .IsUnique();
        }
    }

}
