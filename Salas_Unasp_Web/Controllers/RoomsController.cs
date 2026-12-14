using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalasUnasp.Application.Contracts.Rooms;

namespace SalasUnasp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/salas")]
[Tags("Salas")]
public sealed class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista o inventário de salas.")]
    public async Task<IActionResult> List(CancellationToken ct) =>
        Ok(await roomService.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta uma sala.")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var room = await roomService.GetAsync(id, ct);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    [EndpointSummary("Cadastra uma sala.")]
    public async Task<IActionResult> Create([FromBody] RoomRequest request, CancellationToken ct) =>
        (await roomService.CreateAsync(request, ct))
            .ToActionResult(room => Created($"/api/salas/{room.Id}", room));

    [HttpPut("{id:int}")]
    [EndpointSummary("Atualiza os dados completos da sala.")]
    public async Task<IActionResult> Update(int id, [FromBody] RoomRequest request, CancellationToken ct) =>
        (await roomService.UpdateAsync(id, request, ct)).ToActionResult();

    [HttpDelete("{id:int}")]
    [EndpointSummary("Exclui uma sala sem checklists associados.")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        (await roomService.DeleteAsync(id, ct)).ToActionResult(_ => NoContent());
}
