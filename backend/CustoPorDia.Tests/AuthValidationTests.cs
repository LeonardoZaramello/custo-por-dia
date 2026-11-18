using CustoPorDia.Api.Contracts;
using Xunit;

namespace CustoPorDia.Tests;

public sealed class AuthValidationTests
{
    [Fact]
    public void Aceita_cadastro_valido()
    {
        Dictionary<string, string[]> errors = AuthValidation.ValidateRegister(new RegisterRequest(
            "Ana Silva",
            "ana@example.com",
            "senha-segura-123"));

        Assert.Empty(errors);
    }

    [Fact]
    public void Rejeita_nome_email_e_senha_invalidos()
    {
        Dictionary<string, string[]> errors = AuthValidation.ValidateRegister(new RegisterRequest(
            "A",
            "email-invalido",
            "curta"));

        Assert.Contains("name", errors.Keys);
        Assert.Contains("email", errors.Keys);
        Assert.Contains("password", errors.Keys);
    }

    [Fact]
    public void Rejeita_login_sem_email_ou_senha()
    {
        Dictionary<string, string[]> errors = AuthValidation.ValidateLogin(new LoginRequest("", ""));

        Assert.Contains("email", errors.Keys);
        Assert.Contains("password", errors.Keys);
    }

    [Fact]
    public void Normaliza_email_com_espacos_e_maiusculas()
    {
        Assert.Equal(
            "ana@example.com",
            AuthValidation.NormalizeEmail("  ANA@EXAMPLE.COM "));
    }
}
