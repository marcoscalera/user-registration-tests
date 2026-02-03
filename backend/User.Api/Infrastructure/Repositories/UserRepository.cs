using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Domain;
using UserRegistration.Api.Infrastructure.Data;

namespace UserRegistration.Api.Infrastructure.Repositories;

public interface IUserRepository
{
    Task AddAsync(UserEntity user);
}

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(UserEntity user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
}