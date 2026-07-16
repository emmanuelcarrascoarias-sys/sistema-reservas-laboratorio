using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using LabReservation.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComputadorasController : ControllerBase
{
	private readonly IComputadoraRepository _repository;
	private readonly ILaboratorioRepository _laboratorioRepository;

	public ComputadorasController(
		IComputadoraRepository repository,
		ILaboratorioRepository laboratorioRepository)
	{
		_repository = repository;
		_laboratorioRepository = laboratorioRepository;
	}

	private static ComputadoraModel ToModel(Computadora c) => new()
	{
		Id = c.Id,
		Numero = c.Numero,
		Marca = c.Marca,
		EstaDisponible = c.EstaDisponible,
		LaboratorioId = c.LaboratorioId
	};

	[HttpGet]
	public async Task<ActionResult<IEnumerable<ComputadoraModel>>> GetAll()
	{
		var computadoras = await _repository.GetAllAsync();
		return Ok(computadoras.Select(ToModel));
	}

	[HttpGet("laboratorio/{laboratorioId:int}")]
	public async Task<ActionResult<IEnumerable<ComputadoraModel>>> GetByLaboratorio(int laboratorioId)
	{
		var computadoras = await _repository.GetByLaboratorioAsync(laboratorioId);
		return Ok(computadoras.Select(ToModel));
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<ComputadoraModel>> GetById(int id)
	{
		var computadora = await _repository.GetByIdAsync(id);
		if (computadora is null)
			return NotFound(new ComputadoraNotFoundException(id).Message);

		return Ok(ToModel(computadora));
	}

	[HttpPost]
	public async Task<ActionResult<ComputadoraModel>> Create(ComputadoraModel model)
	{
		if (!await _laboratorioRepository.ExistsAsync(model.LaboratorioId))
			return BadRequest(new LaboratorioNotFoundException(model.LaboratorioId).Message);

		var computadora = new Computadora
		{
			Numero = model.Numero,
			Marca = model.Marca,
			EstaDisponible = model.EstaDisponible,
			LaboratorioId = model.LaboratorioId
		};

		await _repository.AddAsync(computadora);
		model.Id = computadora.Id;

		return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
	}

	[HttpPut("{id:int}")]
	public async Task<IActionResult> Update(int id, ComputadoraModel model)
	{
		var computadora = await _repository.GetByIdAsync(id);
		if (computadora is null)
			return NotFound(new ComputadoraNotFoundException(id).Message);

		if (!await _laboratorioRepository.ExistsAsync(model.LaboratorioId))
			return BadRequest(new LaboratorioNotFoundException(model.LaboratorioId).Message);

		computadora.Numero = model.Numero;
		computadora.Marca = model.Marca;
		computadora.EstaDisponible = model.EstaDisponible;
		computadora.LaboratorioId = model.LaboratorioId;

		await _repository.UpdateAsync(computadora);
		return NoContent();
	}

	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete(int id)
	{
		if (!await _repository.ExistsAsync(id))
			return NotFound(new ComputadoraNotFoundException(id).Message);

		await _repository.DeleteAsync(id);
		return NoContent();
	}
}