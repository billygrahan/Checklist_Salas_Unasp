using Microsoft.AspNetCore.Mvc;

namespace SalasUnasp.Api.Controllers;

[ApiController]
[Tags("Sistema")]
public sealed class SystemController : ControllerBase
{
    [HttpGet("/")]
    [EndpointSummary("Abre a documentação Swagger.")]
    public IActionResult Index() => Redirect("/swagger");

    [HttpGet("/health")]
    [EndpointSummary("Verifica se a API está disponível.")]
    public IActionResult Health() => Ok(new { status = "ok" });
}
