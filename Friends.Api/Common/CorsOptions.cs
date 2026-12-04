namespace Friends.Api.Common;

public class CorsOptions
{
    public const string PolicyName = "FriendsCorsPolicy";
    public const string SectionName = "Cors";
    public required string[] AllowedOrigins { get; set; }
}
