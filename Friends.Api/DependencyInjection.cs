using CloudinaryDotNet;
using FluentValidation;
using Friends.Api.Common;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Admin;
using Friends.Api.DTOs.Auth;
using Friends.Api.DTOs.Members;
using Friends.Api.DTOs.Messages;
using Friends.Api.DTOs.Photos;
using Friends.Api.Entities;
using Friends.Api.Filters;
using Friends.Api.Middleware;
using Friends.Api.Services;
using Friends.Api.Services.Contracts;
using Friends.Api.Validators.Admin;
using Friends.Api.Validators.Auth;
using Friends.Api.Validators.Members;
using Friends.Api.Validators.Messages;
using Friends.Api.Validators.Photos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Friends.Api;

public static class DependencyInjection
{
    public static WebApplicationBuilder AddApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();
        builder.Services.AddSignalR();
        builder.Services.AddRouting(options => options.LowercaseUrls = true);

        return builder;
    }

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<PresenceTracker>();
        builder.Services.AddSingleton<IUserIdProvider, MemberUserIdProvider>();

        builder.Services.AddScoped(typeof(ValidationFilter<>));

        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IAdminService, AdminService>();
        builder.Services.AddScoped<ILikesService, LikesService>();
        builder.Services.AddScoped<IMessagesService, MessagesService>();
        builder.Services.AddScoped<IPhotoStorageService, CloudinaryPhotoStorageService>();
        builder.Services.AddScoped<IPhotosService, PhotosService>();
        builder.Services.AddScoped<IMembersService, MembersService>();

        builder.Services.AddScoped<IValidator<RegisterMemberUserDto>, RegisterMemberUserDtoValidator>();
        builder.Services.AddScoped<IValidator<EditRolesDto>, EditRolesDtoValidator>();
        builder.Services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
        builder.Services.AddScoped<IValidator<CreatePhotoDto>, CreatePhotoDtoValidator>();
        builder.Services.AddScoped<IValidator<SendMessageDto>, SendMessageDtoValidator>();
        builder.Services.AddScoped<IValidator<UpdateMemberDto>, UpdateMemberDtoValidator>();

        return builder;
    }

    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("FriendsDb")));

        return builder;
    }

    public static WebApplicationBuilder AddAuthenticationServices(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

        JwtSettings jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
            ?? throw new InvalidOperationException("JwtSettings section is not configured.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var requestPath = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            (requestPath.StartsWithSegments("/hubs/chat") ||
                             requestPath.StartsWithSegments("/hubs/presence")))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        var problemDetails = new ProblemDetails
                        {
                            Status = StatusCodes.Status401Unauthorized,
                            Title = "Unauthorized",
                            Detail = "Authentication is required to access this resource.",
                            Instance = context.Request.Path
                        };

                        return context.Response.WriteAsJsonAsync(
                            problemDetails,
                            options: null,
                            contentType: "application/problem+json");
                    }
                };
            });

        builder.Services.AddAuthorization();

        return builder;
    }

    public static WebApplicationBuilder AddErrorHandling(this WebApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        return builder;
    }

    public static WebApplicationBuilder AddCorsPolicy(this WebApplicationBuilder builder)
    {
        var corsOptions = builder.Configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>()
            ?? throw new InvalidOperationException("CorsOptions section is not configured."); ;

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(CorsOptions.PolicyName, policy =>
            {
                policy
                    .WithOrigins(corsOptions.AllowedOrigins)
                    .AllowCredentials()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithExposedHeaders(
                        ResponseHeaders.TotalCount,
                        ResponseHeaders.TotalPages
                    );
            });
        });

        return builder;
    }

    public static WebApplicationBuilder AddCloudinary(this WebApplicationBuilder builder)
    {
        var cloudinarySettings = builder.Configuration.GetSection(CloudinarySettings.SectionName).Get<CloudinarySettings>()
            ?? throw new InvalidOperationException("CloudinarySettings section is not configured."); ;

        var account = new Account(
            cloudinarySettings.CloudName,
            cloudinarySettings.ApiKey,
            cloudinarySettings.ApiSecret);

        var cloudinary = new Cloudinary(account) { Api = { Secure = true } };

        builder.Services.AddSingleton(cloudinary);

        return builder;
    }
}
