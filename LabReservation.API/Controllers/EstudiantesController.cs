using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using LabReservation.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
	private readonly IEstudianteRepository _repository;

	public EstudiantesController(IEstudianteRepository repository)
	{
		_repository = repository;
	}

	private static EstudianteModel ToModel(Estudiante e) => new()
	{
		Id = e.Id,
		NombreCompleto = e.NombreCompleto,
		Matricula = e.Matricula,
		Email = e.Email,
		Carrera = e.Carrera
	};

	[HttpGet]
	public async Task<ActionResult<IEnumerable<EstudianteModel>>> GetAll()
	{
		var estudiantes = await _repository.GetAllAsync();
		return Ok(estudiantes.Select(ToModel));
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<EstudianteModel>> GetById(int id)
	{
		var estudiante = await _repository.GetByIdAsync(id);
		if (estudiante is null)
			return NotFound(new EstudianteNotFoundException(id).Message);

		return Ok(ToModel(estudiante));
	}

	[HttpPost]
	public async Task<ActionResult<EstudianteModel>> Create(EstudianteModel model)
	{
		if (await _repository.ExisteMatriculaAsync(model.Matricula))
			return BadRequest(new MatriculaDuplicadaException(model.Matricula).Message);

		var estudiante = new Estudiante
		{
			NombreCompleto = model.NombreCompleto,
			Matricula = model.Matricula,
			Email = model.Email,
			Carrera = model.Carrera
		};

		await _repository.AddAsync(estudiante);
		model.Id = estudiante.Id;

		return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
	}

	[HttpPut("{id:int}")]
	public async Task<IActionResult> Update(int id, EstudianteModel model)
	{
		var estudiante = await _repository.GetByIdAsync(id);
		if (estudiante is null)
			return NotFound(new EstudianteNotFoundException(id).Message);

		estudiante.NombreCompleto = model.NombreCompleto;
		estudiante.Matricula = model.Matricula;
		estudiante.Email = model.Email;
		estudiante.Carrera = model.Carrera;

		await _repository.UpdateAsync(estudiante);
		return NoContent();
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete(int id)
	{
		if (!await _repository.ExistsAsync(id))
			return NotFound(new EstudianteNotFoundException(id).Message);

		await _repository.DeleteAsync(id);
		return NoContent();
	}
}