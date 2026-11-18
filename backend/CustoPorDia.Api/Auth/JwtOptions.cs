namespace CustoPorDia.Api.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CustoPorDia.Api";

    public string Audience { get; set; } = "CustoPorDia.Web";

    public string Key { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 120;
}
