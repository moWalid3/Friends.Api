using Friends.Api.DataAccess.Configurations;
using Friends.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Friends.Api.DataAccess;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MemberLike> Likes => Set<MemberLike>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Photo> Photos => Set<Photo>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new MemberConfiguration());
        modelBuilder.ApplyConfiguration(new MemberLikeConfiguration());
        modelBuilder.ApplyConfiguration(new MessageConfiguration());
        modelBuilder.ApplyConfiguration(new PhotoConfiguration());

        SeedRoles(modelBuilder);
        ConfigureDateTimeConverters(modelBuilder);
    }

    private static void SeedRoles(ModelBuilder builder)
    {
        IdentityRole memberRole = new()
        {
            Id = "84e26b8f-dbca-486d-94e4-7e7a660d809d",
            Name = Common.Roles.Member,
            NormalizedName = Common.Roles.Member.ToUpper(),
            ConcurrencyStamp = "0a63ce37-8b31-4984-a979-6492a6074d3f"
        };
        IdentityRole librarianRole = new()
        {
            Id = "4bcb3a23-758c-4c51-8973-af3cd49efbba",
            Name = Common.Roles.Admin,
            NormalizedName = Common.Roles.Admin.ToUpper(),
            ConcurrencyStamp = "7e80cd17-8176-4668-819f-9377010db437"
        };

        builder.Entity<IdentityRole>().HasData(memberRole, librarianRole);
    }

    private static void ConfigureDateTimeConverters(ModelBuilder modelBuilder)
    {
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null
        );

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(nullableDateTimeConverter);
                }
            }
        }
    }
}
