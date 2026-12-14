using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SalasUnasp.Application.Contracts.Checklists;
using SalasUnasp.Domain;

namespace SalasUnasp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/checklists")]
[Tags("Checklists")]
public sealed class ChecklistsController(IChecklistService checklistService) : ControllerBase
{
    [HttpGet("/api/publico/checklists")]
    [EndpointSummary("Lista todos os checklists, do mais recente para o mais antigo.")]
    public async Task<IActionResult> ListAll(CancellationToken ct) =>
        Ok(await checklistService.ListAllAsync(ct));

    [HttpGet("/api/publico/checklists/dia")]
    [EndpointSummary("Lista checklists de um dia, opcionalmente filtrados por sala.")]
    public async Task<IActionResult> ListByDay([FromQuery, BindRequired] DateOnly data, [FromQuery] int? salaId, CancellationToken ct) =>
        Ok(await checklistService.ListByDayAsync(data, salaId, ct));

    [HttpGet("/api/publico/checklists/mes")]
    [EndpointSummary("Lista todos os checklists de um mês.")]
    public async Task<IActionResult> ListByMonth([FromQuery, BindRequired] int ano, [FromQuery, BindRequired] int mes, [FromQuery] int? salaId, CancellationToken ct) =>
        (await checklistService.ListByMonthAsync(ano, mes, salaId, ct)).ToActionResult();

    [HttpGet("/api/publico/checklists/salas/{salaId:int}/ultimo")]
    [EndpointSummary("Retorna o checklist mais recente de uma sala.")]
    public async Task<IActionResult> GetLatest(int salaId, CancellationToken ct)
    {
        var checklist = await checklistService.GetLatestAsync(salaId, ct);
        return checklist is null
            ? NotFound(new { message = "Nenhum checklist encontrado para essa sala." })
            : Ok(checklist);
    }

    [HttpPost]
    [EndpointSummary("Registra o checklist diário de uma sala.")]
    public async Task<IActionResult> Create([FromBody] ChecklistRequest request, CancellationToken ct) =>
        (await checklistService.CreateAsync(request, User.GetUserId(), User.Identity?.Name ?? "", ct))
            .ToActionResult(item => Created($"/api/checklists/{item.Id}", item));

    [HttpPut("{id:int}")]
    [EndpointSummary("Altera checklist próprio; gestor pode alterar qualquer checklist.")]
    public async Task<IActionResult> Update(int id, [FromBody] ChecklistRequest request, CancellationToken ct) =>
        (await checklistService.UpdateAsync(id, request, User.GetUserId(), User.IsInRole(Roles.User), ct))
            .ToActionResult();

    [HttpDelete("{id:int}")]
    [EndpointSummary("Remove checklist próprio; gestor pode remover qualquer checklist.")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        (await checklistService.DeleteAsync(id, User.GetUserId(), User.IsInRole(Roles.User), ct))
            .ToActionResult(_ => NoContent());
}
