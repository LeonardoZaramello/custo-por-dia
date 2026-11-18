using System.Net.Mail;

namespace CustoPorDia.Api.Contracts;

public static class AuthValidation
{
    private const int MinPasswordLength = 8;
    private const int MaxPasswordLength = 128;

    public static Dictionary<string, string[]> ValidateRegister(RegisterRequest request)
    {
        Dictionary<string, string[]> errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        string name = request.Name?.Trim() ?? string.Empty;
        if (name.Length is < 2 or > 120)
        {
            errors["name"] = ["O nome deve ter entre 2 e 120 caracteres."];
        }

        string email = request.Email?.Trim() ?? string.Empty;
        if (!IsValidEmail(email))
        {
            errors["email"] = ["Informe um e-mail válido."];
        }

        if (request.Password is null ||
            request.Password.Length is < MinPasswordLength or > MaxPasswordLength)
        {
            errors["password"] = ["A senha deve ter entre 8 e 128 caracteres."];
        }

        return errors;
    }

    public static Dictionary<string, string[]> ValidateLogin(LoginRequest request)
    {
        Dictionary<string, string[]> errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        string email = request.Email?.Trim() ?? string.Empty;
        if (!IsValidEmail(email))
        {
            errors["email"] = ["Informe um e-mail válido."];
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors["password"] = ["Informe a senha."];
        }

        return errors;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 255)
        {
            return false;
        }

        return MailAddress.TryCreate(email, out _);
    }
}
