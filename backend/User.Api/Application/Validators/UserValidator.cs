using System.Text.RegularExpressions;
using UserRegistration.Api.Domain;

namespace UserRegistration.Api.Application.Validators;

public static class UserValidator
{
    public static void Validate(UserEntity user)
    {
        if (string.IsNullOrWhiteSpace(user.Name))
            throw new ArgumentException("Nome é obrigatório");

        if (user.Name.Length < 3 || user.Name.Length > 50)
            throw new ArgumentException("Nome deve ter entre 3 e 50 caracteres");

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new ArgumentException("Email é obrigatório");

        if (!Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Email inválido");
    }
}