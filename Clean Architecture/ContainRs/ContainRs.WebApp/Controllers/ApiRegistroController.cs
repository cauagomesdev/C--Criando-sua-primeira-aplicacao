using ContainRs.Application.UseCases;
using ContainRs.Domain.Models;
using ContainRs.WebApp.Data;
using ContainRs.WebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContainRs.WebApp.Controllers;

[Route("api/registros")]
[ApiController]
public class ApiRegistroController : ControllerBase
{
    private readonly AppDbContext context;

    public ApiRegistroController(AppDbContext context)
    {
        this.context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(RegistroViewModel request)
    {
        var useCase = new RegistrarCliente(
            request.Nome,
            new Email(request.Email),
            request.CPF,
            request.Celular,
            request.CEP,
            request.Rua,
            request.Numero,
            request.Complemento,
            request.Bairro,
            request.Municipio,
            UfStringConverter.From(request.Estado),
            context
        );

        await useCase.ExecutarAsync();

        return Ok();
    }
}
