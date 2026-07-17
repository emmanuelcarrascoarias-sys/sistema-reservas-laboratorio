using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Laboratorio;
using LabReservation.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LaboratoriosController : ControllerBase
{
    private readonly ILaboratorioService _service;

    public LaboratoriosController(ILaboratorioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LaboratorioDto>>> GetAll()
    {
        var laboratorios = await _service.ObtenerTodosAsync();
        return Ok(laboratorios);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LaboratorioDto>> GetById(int id)
    {
        var laboratorio = await _service.ObtenerPorIdAsync(id);
        if (laboratorio is null)
            return NotFound(new LaboratorioNotFoundException(id).Message);

        return Ok(laboratorio);
    }

    [HttpPost]
    public async Task<ActionResult<LaboratorioDto>> Create(CrearLaboratorioDto dto)
    {
        try
        {
            var creado = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (LaboratorioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ActualizarLaboratorioDto dto)
    {
        try
        {
            await _service.ActualizarAsync(id, dto);
            return NoContent();
        }
        catch (LaboratorioNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (LaboratorioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.EliminarAsync(id);
            return NoContent();
        }
        catch (LaboratorioNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}