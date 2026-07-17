using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Computadora;
using LabReservation.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComputadorasController : ControllerBase
{
    private readonly IComputadoraService _service;

    public ComputadorasController(IComputadoraService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComputadoraDto>>> GetAll()
    {
        var computadoras = await _service.ObtenerTodosAsync();
        return Ok(computadoras);
    }

    [HttpGet("laboratorio/{laboratorioId:int}")]
    public async Task<ActionResult<IEnumerable<ComputadoraDto>>> GetByLaboratorio(int laboratorioId)
    {
        var computadoras = await _service.ObtenerPorLaboratorioAsync(laboratorioId);
        return Ok(computadoras);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ComputadoraDto>> GetById(int id)
    {
        var computadora = await _service.ObtenerPorIdAsync(id);
        if (computadora is null)
            return NotFound(new ComputadoraNotFoundException(id).Message);

        return Ok(computadora);
    }

    [HttpPost]
    public async Task<ActionResult<ComputadoraDto>> Create(CrearComputadoraDto dto)
    {
        try
        {
            var creado = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (LaboratorioNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ComputadoraException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ActualizarComputadoraDto dto)
    {
        try
        {
            await _service.ActualizarAsync(id, dto);
            return NoContent();
        }
        catch (ComputadoraNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (LaboratorioNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ComputadoraException ex)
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
        catch (ComputadoraNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}