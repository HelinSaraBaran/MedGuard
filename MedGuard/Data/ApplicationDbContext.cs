using MedGuard.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MedGuard.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(employee =>
            {
                employee.Property(user => user.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                employee.Property(user => user.Department)
                    .IsRequired()
                    .HasMaxLength(50);
            });
        }
    }
}