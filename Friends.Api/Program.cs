using Friends.Api.Common;
using Friends.Api.Hubs;
using Scalar.AspNetCore;

namespace Friends.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder
            .AddApiServices()
            .AddApplicationServices()
            .AddDatabase()
            .AddAuthenticationServices()
            .AddErrorHandling()
            .AddCorsPolicy()
            .AddCloudinary();

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseCors(CorsOptions.PolicyName);
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHub<ChatHub>("/hubs/chat");
        app.MapHub<PresenceHub>("/hubs/presence");

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.Run();
    }
}
