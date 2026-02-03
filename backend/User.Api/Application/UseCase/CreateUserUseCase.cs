using UserRegistration.Api.Domain;
using UserRegistration.Api.Application.Validators;
using UserRegistration.Api.Infrastructure.Repositories;

namespace UserRegistration.Api.Application.UseCases;

public class CreateUserUseCase
{
    private readonly IUserRepository _repository;

    public CreateUserUseCase(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(string name, string email)
    {
        var user = new UserEntity(name, email);
        UserValidator.Validate(user);
        await _repository.AddAsync(user);
    }
}