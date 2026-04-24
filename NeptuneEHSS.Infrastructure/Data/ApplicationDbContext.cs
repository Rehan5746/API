using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NeptuneEHSS.Domain.Entities;

namespace NeptuneEHSS.Infrastructure.Data;

// We swap 'DbContext' for 'IdentityDbContext<User, Role, int>'
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<User, Role, int>(options)
{
    // Your existing table stays exactly where it is!
    public DbSet<Incident> Incidents { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        // 1. MUST call the base first so Microsoft does its internal setup
        base.OnModelCreating(builder);

        // 2. Rename the tables to strip out the "AspNet" prefix
        builder.Entity<User>().ToTable("Users");
        builder.Entity<Role>().ToTable("Roles");
        builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
    }
}