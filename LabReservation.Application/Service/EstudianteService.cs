using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Estudiante;
using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using System.Text.RegularExpressions;

namespace LabReservation.Application.Service;

public class EstudianteService : IEstudianteService
{
	private readonly IEstudianteRepository _repository;

	public EstudianteService(IEstudianteRepository repository)
	{
		_repository = repository;
	}

	private static EstudianteDto ToDto(Estudiante e) => new()
	{
		Id = e.Id,
		NombreCompleto = e.NombreCompleto,
		Matricula = e.Matricula,
		Email = e.Email,
		Carrera = e.Carrera
	};

	public async Task<IEnumerable<EstudianteDto>> ObtenerTodosAsync()
	{
		var estudiantes = await _repository.GetAllAsync();
		return estudiantes.Select(ToDto);
	}

	public async Task<EstudianteDto?> ObtenerPorIdAsync(int id)
	{
		var estudiante = await _repository.GetByIdAsync(id);
		return estudiante is null ? null : ToDto(estudiante);
	}

	public async Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto)
	{
		await ValidarAsync(dto.NombreCompleto, dto.Matricula, dto.Email, dto.Carrera, matriculaIdAExcluir: null);

		var estudiante = new Estudiante
		{
			NombreCompleto = dto.NombreCompleto.Trim(),
			Matricula = dto.Matricula.Trim(),
			Email = dto.Email.Trim(),
			Carrera = dto.Carrera.Trim()
		};

		await _repository.AddAsync(estudiante);
		return ToDto(estudiante);
	}

	public async Task ActualizarAsync(int id, ActualizarEstudianteDto dto)
	{
		var estudiante = await _repository.GetByIdAsync(id)
			?? throw new EstudianteNotFoundException(id);

		await ValidarAsync(dto.NombreCompleto, dto.Matricula, dto.Email, dto.Carrera, matriculaIdAExcluir: id);

		estudiante.NombreCompleto = dto.NombreCompleto.Trim();
		estudiante.Matricula = dto.Matricula.Trim();
		estudiante.Email = dto.Email.Trim();
		estudiante.Carrera = dto.Carrera.Trim();

		await _repository.UpdateAsync(estudiante);
	}

	public async Task EliminarAsync(int id)
	{
		if (!await _repository.ExistsAsync(id))
			throw new EstudianteNotFoundException(id);

		await _repository.DeleteAsync(id);
	}

	private async Task ValidarAsync(string nombreCompleto, string matricula, string email, string carrera, int? matriculaIdAExcluir)
	{
		if (string.IsNullOrWhiteSpace(nombreCompleto))
			throw new EstudianteException("El nombre completo es obligatorio.");

		if (string.IsNullOrWhiteSpace(matricula))
			throw new EstudianteException("La matrícula es obligatoria.");

		if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			throw new EstudianteException("El correo electrónico no tiene un formato válido.");

		if (string.IsNullOrWhiteSpace(carrera))
			throw new EstudianteException("La carrera es obligatoria.");

		var existente = await _repository.GetByMatriculaAsync(matricula.Trim());
		if (existente is not null && existente.Id != matriculaIdAExcluir)
			throw new MatriculaDuplicadaException(matricula);
	}
}