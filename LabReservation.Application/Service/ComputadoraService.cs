using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Computadora;
using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;

namespace LabReservation.Application.Service;

public class ComputadoraService : IComputadoraService
{
	private readonly IComputadoraRepository _repository;
	private readonly ILaboratorioRepository _laboratorioRepository;

	public ComputadoraService(IComputadoraRepository repository, ILaboratorioRepository laboratorioRepository)
	{
		_repository = repository;
		_laboratorioRepository = laboratorioRepository;
	}

	private static ComputadoraDto ToDto(Computadora c) => new()
	{
		Id = c.Id,
		Numero = c.Numero,
		Marca = c.Marca,
		EstaDisponible = c.EstaDisponible,
		LaboratorioId = c.LaboratorioId
	};

	public async Task<IEnumerable<ComputadoraDto>> ObtenerTodosAsync()
	{
		var computadoras = await _repository.GetAllAsync();
		return computadoras.Select(ToDto);
	}

	public async Task<IEnumerable<ComputadoraDto>> ObtenerPorLaboratorioAsync(int laboratorioId)
	{
		var computadoras = await _repository.GetByLaboratorioAsync(laboratorioId);
		return computadoras.Select(ToDto);
	}

	public async Task<ComputadoraDto?> ObtenerPorIdAsync(int id)
	{
		var computadora = await _repository.GetByIdAsync(id);
		return computadora is null ? null : ToDto(computadora);
	}

	public async Task<ComputadoraDto> CrearAsync(CrearComputadoraDto dto)
	{
		await ValidarAsync(dto.Numero, dto.Marca, dto.LaboratorioId);

		var computadora = new Computadora
		{
			Numero = dto.Numero.Trim(),
			Marca = dto.Marca.Trim(),
			EstaDisponible = dto.EstaDisponible,
			LaboratorioId = dto.LaboratorioId
		};

		await _repository.AddAsync(computadora);
		return ToDto(computadora);
	}

	public async Task ActualizarAsync(int id, ActualizarComputadoraDto dto)
	{
		var computadora = await _repository.GetByIdAsync(id)
			?? throw new ComputadoraNotFoundException(id);

		await ValidarAsync(dto.Numero, dto.Marca, dto.LaboratorioId);

		computadora.Numero = dto.Numero.Trim();
		computadora.Marca = dto.Marca.Trim();
		computadora.EstaDisponible = dto.EstaDisponible;
		computadora.LaboratorioId = dto.LaboratorioId;

		await _repository.UpdateAsync(computadora);
	}

	public async Task EliminarAsync(int id)
	{
		if (!await _repository.ExistsAsync(id))
			throw new ComputadoraNotFoundException(id);

		await _repository.DeleteAsync(id);
	}

	private async Task ValidarAsync(string numero, string marca, int laboratorioId)
	{
		if (string.IsNullOrWhiteSpace(numero))
			throw new ComputadoraException("El número de la computadora es obligatorio.");

		if (string.IsNullOrWhiteSpace(marca))
			throw new ComputadoraException("La marca de la computadora es obligatoria.");

		if (!await _laboratorioRepository.ExistsAsync(laboratorioId))
			throw new LaboratorioNotFoundException(laboratorioId);
	}
}