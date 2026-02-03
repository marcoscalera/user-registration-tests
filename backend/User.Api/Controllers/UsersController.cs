using Microsoft.AspNetCore.Mvc;
using UserRegistration.Api.Application.UseCases;

namespace UserRegistration.Api.Controllers; 
[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly CreateUserUseCase _createUserUseCase;

    public UsersController(CreateUserUseCase createUserUseCase)
    {
        _createUserUseCase = createUserUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        try
        {
            await _createUserUseCase.Execute(request.Name, request.Email);
            return Ok(new { message = "Usuário criado com sucesso" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Erro interno no servidor", details = ex.Message });
        }
    }
}

public record CreateUserRequest(string Name, string Email);