using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Reserva;
using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;

namespace LabReservation.Application.Service;

public class ReservaService : IReservaService
{
	private readonly IReservaRepository _repository;
	private readonly IEstudianteRepository _estudianteRepository;
	private readonly ILaboratorioRepository _laboratorioRepository;
	private readonly IComputadoraRepository _computadoraRepository;

	public ReservaService(
		IReservaRepository repository,
		IEstudianteRepository estudianteRepository,
		ILaboratorioRepository laboratorioRepository,
		IComputadoraRepository computadoraRepository)
	{
		_repository = repository;
		_estudianteRepository = estudianteRepository;
		_laboratorioRepository = laboratorioRepository;
		_computadoraRepository = computadoraRepository;
	}

	private static ReservaDto ToDto(Reserva r) => new()
	{
		Id = r.Id,
		EstudianteId = r.EstudianteId,
		LaboratorioId = r.LaboratorioId,
		ComputadoraId = r.ComputadoraId,
		FechaReserva = r.FechaReserva,
		HoraInicio = r.HoraInicio,
		HoraFin = r.HoraFin,
		Proposito = r.Proposito,
		Estado = r.Estado.ToString()
	};

	public async Task<IEnumerable<ReservaDto>> ObtenerTodosAsync()
	{
		var reservas = await _repository.GetAllAsync();
		return reservas.Select(ToDto);
	}

	public async Task<IEnumerable<ReservaDto>> ObtenerPorEstudianteAsync(int estudianteId)
	{
		var reservas = await _repository.GetByEstudianteAsync(estudianteId);
		return reservas.Select(ToDto);
	}

	public async Task<IEnumerable<ReservaDto>> ObtenerPorLaboratorioAsync(int laboratorioId)
	{
		var reservas = await _repository.GetByLaboratorioAsync(laboratorioId);
		return reservas.Select(ToDto);
	}

	public async Task<ReservaDto?> ObtenerPorIdAsync(int id)
	{
		var reserva = await _repository.GetByIdAsync(id);
		return reserva is null ? null : ToDto(reserva);
	}

	public async Task<ReservaDto> CrearAsync(CrearReservaDto dto)
	{
		await ValidarAsync(dto.EstudianteId, dto.LaboratorioId, dto.ComputadoraId,
			dto.FechaReserva, dto.HoraInicio, dto.HoraFin, dto.Proposito,
			reservaIdAExcluir: null);

		var reserva = new Reserva
		{
			EstudianteId = dto.EstudianteId,
			LaboratorioId = dto.LaboratorioId,
			ComputadoraId = dto.ComputadoraId,
			FechaReserva = dto.FechaReserva.Date,
			HoraInicio = dto.HoraInicio,
			HoraFin = dto.HoraFin,
			Proposito = dto.Proposito.Trim(),
			Estado = EstadoReserva.Pendiente
		};

		await _repository.AddAsync(reserva);
		return ToDto(reserva);
	}

	public async Task ActualizarAsync(int id, ActualizarReservaDto dto)
	{
		var reserva = await _repository.GetByIdAsync(id)
			?? throw new ReservaNotFoundException(id);

		await ValidarAsync(dto.EstudianteId, dto.LaboratorioId, dto.ComputadoraId,
			dto.FechaReserva, dto.HoraInicio, dto.HoraFin, dto.Proposito,
			reservaIdAExcluir: id);

		if (!Enum.TryParse<EstadoReserva>(dto.Estado, true, out var estado))
			throw new ReservaException("Estado de reserva no válido. Use: Pendiente, Confirmada, Cancelada, Completada.");

		reserva.EstudianteId = dto.EstudianteId;
		reserva.LaboratorioId = dto.LaboratorioId;
		reserva.ComputadoraId = dto.ComputadoraId;
		reserva.FechaReserva = dto.FechaReserva.Date;
		reserva.HoraInicio = dto.HoraInicio;
		reserva.HoraFin = dto.HoraFin;
		reserva.Proposito = dto.Proposito.Trim();
		reserva.Estado = estado;

		await _repository.UpdateAsync(reserva);
	}

	public async Task EliminarAsync(int id)
	{
		if (!await _repository.ExistsAsync(id))
			throw new ReservaNotFoundException(id);

		await _repository.DeleteAsync(id);
	}

	/// <summary>
	/// Valida cada campo de la reserva, incluyendo que no se solape con otra
	/// reserva existente para el mismo laboratorio/computadora y horario.
	/// </summary>
	private async Task ValidarAsync(
		int estudianteId,
		int laboratorioId,
		int? computadoraId,
		DateTime fechaReserva,
		TimeSpan horaInicio,
		TimeSpan horaFin,
		string proposito,
		int? reservaIdAExcluir)
	{
		if (!await _estudianteRepository.ExistsAsync(estudianteId))
			throw new EstudianteNotFoundException(estudianteId);

		if (!await _laboratorioRepository.ExistsAsync(laboratorioId))
			throw new LaboratorioNotFoundException(laboratorioId);

		if (computadoraId.HasValue && !await _computadoraRepository.ExistsAsync(computadoraId.Value))
			throw new ComputadoraNotFoundException(computadoraId.Value);

		if (fechaReserva.Date < DateTime.UtcNow.Date)
			throw new ReservaException("No se puede reservar en una fecha pasada.");

		if (horaFin <= horaInicio)
			throw new ReservaHorarioInvalidoException();

		if (string.IsNullOrWhiteSpace(proposito))
			throw new ReservaException("El propósito de la reserva es obligatorio.");

		var haySolapamiento = await _repository.ExisteSolapamientoAsync(
			laboratorioId, computadoraId, fechaReserva, horaInicio, horaFin, reservaIdAExcluir);

		if (haySolapamiento)
			throw new ReservaSolapadaException();
	}
}