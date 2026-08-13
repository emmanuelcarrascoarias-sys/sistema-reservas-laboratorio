using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Reserva;
using LabReservation.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _service;

    public ReservasController(IReservaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaDto>>> GetAll()
    {
        var reservas = await _service.ObtenerTodosAsync();
        return Ok(reservas);
    }

    [HttpGet("estudiante/{estudianteId:int}")]
    public async Task<ActionResult<IEnumerable<ReservaDto>>> GetByEstudiante(int estudianteId)
    {
        var reservas = await _service.ObtenerPorEstudianteAsync(estudianteId);
        return Ok(reservas);
    }

    [HttpGet("laboratorio/{laboratorioId:int}")]
    public async Task<ActionResult<IEnumerable<ReservaDto>>> GetByLaboratorio(int laboratorioId)
    {
        var reservas = await _service.ObtenerPorLaboratorioAsync(laboratorioId);
        return Ok(reservas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaDto>> GetById(int id)
    {
        var reserva = await _service.ObtenerPorIdAsync(id);
        if (reserva is null)
            return NotFound(new ReservaNotFoundException(id).Message);

        return Ok(reserva);
    }

    [HttpPost]
    public async Task<ActionResult<ReservaDto>> Create(CrearReservaDto dto)
    {
        var creada = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ActualizarReservaDto dto)
    {
        await _service.ActualizarAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}
