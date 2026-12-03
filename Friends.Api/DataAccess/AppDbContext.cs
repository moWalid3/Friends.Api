using Friends.Api.DataAccess.Configurations;
using Friends.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.DataAccess;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public DbSet<Member> Members => Set<Member>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new MemberConfiguration());
    }
}
