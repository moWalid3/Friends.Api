using Friends.Api.DataAccess.Configurations;
using Friends.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Friends.Api.DataAccess;

public class AppDbContext : IdentityDbContext<AppUser>
{
    private const string AdminRoleId = "4bcb3a23-758c-4c51-8973-af3cd49efbba";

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
        SeedAdmin(modelBuilder);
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
        IdentityRole adminRole = new()
        {
            Id = AdminRoleId,
            Name = Common.Roles.Admin,
            NormalizedName = Common.Roles.Admin.ToUpper(),
            ConcurrencyStamp = "7e80cd17-8176-4668-819f-9377010db437"
        };
        IdentityRole moderatorRole = new()
        {
            Id = "5f5759d3-bcc0-490e-82ef-87bf1deb044b",
            Name = Common.Roles.Moderator,
            NormalizedName = Common.Roles.Moderator.ToUpper(),
            ConcurrencyStamp = "959ccec3-4fc3-4760-a823-6144cbf23baf"
        };

        builder.Entity<IdentityRole>().HasData(memberRole, adminRole, moderatorRole);
    }

    private static void SeedAdmin(ModelBuilder builder)
    {
        const string adminUserId = "e7e43e60-3af7-47a8-88c4-12090d115b75";
        const string adminMemberId = "6bc72192-a83e-4e15-8fcf-9963d012a54d";
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.Entity<AppUser>().HasData(new AppUser
        {
            Id = adminUserId,
            UserName = "admin@gmail.com",
            NormalizedUserName = "ADMIN@GMAIL.COM",
            Email = "admin@gmail.com",
            NormalizedEmail = "ADMIN@GMAIL.COM",
            EmailConfirmed = true,
            PasswordHash = "AQAAAAIAAYagAAAAED3ge8UvqebyZJp5Nl3QkxEkkEvNvd33ajY3AkNIVq/lnwoanzhfnnRbP/Y5vCyVng==",
            SecurityStamp = "d8e6e5d5-578a-4416-8a83-16aec775adfc",
            ConcurrencyStamp = "2eec5f29-8db9-4cd7-9880-825eaa81b9cb",
            LockoutEnabled = false
        });

        builder.Entity<Member>().HasData(new Member
        {
            Id = adminMemberId,
            Name = "Admin",
            City = "Unknown",
            Country = "Unknown",
            Gender = Entities.Enums.Gender.Male,
            DateOfBirth = new DateOnly(2000, 1, 1),
            Created = created,
            LastActive = created,
            UserId = adminUserId
        });

        builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
        {
            UserId = adminUserId,
            RoleId = AdminRoleId
        });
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
