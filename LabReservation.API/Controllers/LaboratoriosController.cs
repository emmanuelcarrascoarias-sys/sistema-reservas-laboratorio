using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using LabReservation.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LaboratoriosController : ControllerBase
{
	private readonly ILaboratorioRepository _repository;

	public LaboratoriosController(ILaboratorioRepository repository)
	{
		_repository = repository;
	}

	private static LaboratorioModel ToModel(Laboratorio l) => new()
	{
		Id = l.Id,
		Nombre = l.Nombre,
		Descripcion = l.Descripcion,
		Tipo = l.Tipo.ToString(),
		Capacidad = l.Capacidad,
		Ubicacion = l.Ubicacion,
		EstaDisponible = l.EstaDisponible
	};

	[HttpGet]
	public async Task<ActionResult<IEnumerable<LaboratorioModel>>> GetAll()
	{
		var laboratorios = await _repository.GetAllAsync();
		return Ok(laboratorios.Select(ToModel));
	}

	[HttpGet("disponibles")]
	public async Task<ActionResult<IEnumerable<LaboratorioModel>>> GetDisponibles()
	{
		var laboratorios = await _repository.GetDisponiblesAsync();
		return Ok(laboratorios.Select(ToModel));
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<LaboratorioModel>> GetById(int id)
	{
		var laboratorio = await _repository.GetByIdAsync(id);
		if (laboratorio is null)
			return NotFound(new LaboratorioNotFoundException(id).Message);

		return Ok(ToModel(laboratorio));
	}

	[HttpPost]
	public async Task<ActionResult<LaboratorioModel>> Create(LaboratorioModel model)
	{
		if (!Enum.TryParse<TipoLaboratorio>(model.Tipo, true, out var tipo))
			return BadRequest("Tipo de laboratorio no válido. Use: Computo, Redes, Electronica, Multimedia.");

		var laboratorio = new Laboratorio
		{
			Nombre = model.Nombre,
			Descripcion = model.Descripcion,
			Tipo = tipo,
			Capacidad = model.Capacidad,
			Ubicacion = model.Ubicacion,
			EstaDisponible = model.EstaDisponible
		};

		await _repository.AddAsync(laboratorio);
		model.Id = laboratorio.Id;
		model.Tipo = laboratorio.Tipo.ToString();

		return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
	}

	[HttpPut("{id:int}")]
	public async Task<IActionResult> Update(int id, LaboratorioModel model)
	{
		var laboratorio = await _repository.GetByIdAsync(id);
		if (laboratorio is null)
			return NotFound(new LaboratorioNotFoundException(id).Message);

		if (!Enum.TryParse<TipoLaboratorio>(model.Tipo, true, out var tipo))
			return BadRequest("Tipo de laboratorio no válido. Use: Computo, Redes, Electronica, Multimedia.");

		laboratorio.Nombre = model.Nombre;
		laboratorio.Descripcion = model.Descripcion;
		laboratorio.Tipo = tipo;
		laboratorio.Capacidad = model.Capacidad;
		laboratorio.Ubicacion = model.Ubicacion;
		laboratorio.EstaDisponible = model.EstaDisponible;

		await _repository.UpdateAsync(laboratorio);
		return NoContent();
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete(int id)
	{
		if (!await _repository.ExistsAsync(id))
			return NotFound(new LaboratorioNotFoundException(id).Message);

		await _repository.DeleteAsync(id);
		return NoContent();
	}
}