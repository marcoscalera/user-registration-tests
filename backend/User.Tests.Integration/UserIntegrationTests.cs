using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using UserRegistration.Api.Infrastructure.Data;
using UserRegistration.Api.Domain; 
using Xunit;

namespace User.Tests.Integration;

public class UserIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public UserIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("TestDbIntegration"));
            });
        });
    }

    [Fact]
    public async Task Deve_Criar_Usuario_Via_API_E_Salvar_No_Banco()
    {
        
        var client = _factory.CreateClient();
        var novoUsuario = new { Name = "Marcos Teste", Email = "marcos@teste.com" };

        var response = await client.PostAsJsonAsync("/users", novoUsuario);

        response.EnsureSuccessStatusCode();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userNoBanco = await db.Users.FirstOrDefaultAsync(u => u.Email == "marcos@teste.com");

        Assert.NotNull(userNoBanco);
        Assert.Equal("Marcos Teste", userNoBanco.Name);
    }
}