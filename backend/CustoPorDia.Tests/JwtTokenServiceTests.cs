using System.IdentityModel.Tokens.Jwt;
using CustoPorDia.Api.Auth;
using CustoPorDia.Api.Data;
using Microsoft.Extensions.Options;
using Xunit;

namespace CustoPorDia.Tests;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void Gera_token_com_subject_email_nome_e_expiracao()
    {
        IOptions<JwtOptions> options = Options.Create(new JwtOptions
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            Key = new string('k', 64),
            ExpirationMinutes = 60
        });

        UserRecord user = new UserRecord
        {
            Id = Guid.NewGuid(),
            Name = "Ana Silva",
            Email = "ana@example.com"
        };

        IssuedToken issued = new JwtTokenService(options).Create(user);
        JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(user.Id.ToString("D"), token.Claims.Single(c => c.Type == "sub").Value);
        Assert.Equal("ana@example.com", token.Claims.Single(c => c.Type == "email").Value);
        Assert.Equal("Ana Silva", token.Claims.Single(c => c.Type == "name").Value);
        Assert.Equal("test-issuer", token.Issuer);
        Assert.Equal("test-audience", token.Audiences.Single());
        Assert.True(issued.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(55));
        Assert.True(issued.ExpiresAtUtc < DateTime.UtcNow.AddMinutes(65));
    }
}
