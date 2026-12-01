using BlazorExamenVoorbereiding.Models;
using BlazorExamenVoorbereiding.Models.Accounts;
using Microsoft.EntityFrameworkCore;

namespace BlazorExamenVoorbereiding.DataContext
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
        { }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
        public DbSet<IsUser2FA> IsUser2FAs { get; set; }
        public DbSet<_2FA> _2FAs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Unique
            modelBuilder.Entity<User>().HasIndex(c => c.Email).IsUnique();
            modelBuilder.Entity<IsUser2FA>().HasIndex(c => c.UserId).IsUnique();
            modelBuilder.Entity<_2FA>().HasIndex(ui => new { ui.UserId, ui.CreatedAt });
            //OtO
            modelBuilder.Entity<User>().HasOne(o => o.IsUser2FA).WithOne(o => o.User).HasForeignKey<IsUser2FA>(c => c.UserId);

            //OtM
            modelBuilder.Entity<User>().HasOne(o => o.Role).WithMany(m => m.Users).HasForeignKey(c => c.RoleId);
            modelBuilder.Entity<_2FA>().HasOne(o => o.User).WithMany(m => m._2FAs).HasForeignKey(c => c.UserId);
        }
    }
}
