using Xunit;
using UserRegistration.Api.Application.Validators;
using UserRegistration.Api.Domain;

namespace User.Tests.Unit;

public class UserValidatorTests
{
    [Fact]
    public void Deve_Lancar_Erro_Quando_Nome_For_Curto()
    {
        var user = new UserEntity("Jo", "teste@email.com");

        var ex = Assert.Throws<ArgumentException>(() => UserValidator.Validate(user));
        Assert.Equal("Nome deve ter entre 3 e 50 caracteres", ex.Message);
    }

    [Fact]
    public void Deve_Lancar_Erro_Quando_Email_Invalido()
    {
        var user = new UserEntity("Joao", "email-invalido");

        var ex = Assert.Throws<ArgumentException>(() => UserValidator.Validate(user));
        Assert.Equal("Email inválido", ex.Message);
    }

    [Fact]
    public void Nao_Deve_Lancar_Erro_Quando_Usuario_Valido()
    {
        var user = new UserEntity("Marcos", "marcos@teste.com");

        UserValidator.Validate(user);
    }
}