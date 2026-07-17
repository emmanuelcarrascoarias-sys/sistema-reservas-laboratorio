using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Estudiante;
using LabReservation.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly IEstudianteService _service;

    public EstudiantesController(IEstudianteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstudianteDto>>> GetAll()
    {
        var estudiantes = await _service.ObtenerTodosAsync();
        return Ok(estudiantes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EstudianteDto>> GetById(int id)
    {
        var estudiante = await _service.ObtenerPorIdAsync(id);
        if (estudiante is null)
            return NotFound(new EstudianteNotFoundException(id).Message);

        return Ok(estudiante);
    }

    [HttpPost]
    public async Task<ActionResult<EstudianteDto>> Create(CrearEstudianteDto dto)
    {
        try
        {
            var creado = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }
        catch (EstudianteException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ActualizarEstudianteDto dto)
    {
        try
        {
            await _service.ActualizarAsync(id, dto);
            return NoContent();
        }
        catch (EstudianteNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (EstudianteException ex)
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
        catch (EstudianteNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}