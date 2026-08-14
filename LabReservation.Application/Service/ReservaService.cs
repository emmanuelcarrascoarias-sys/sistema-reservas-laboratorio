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
        if (reserva == null) throw new ReservaException($"Reserva con ID {id} no encontrada");
        return ToDto(reserva);
    }

    public async Task<ReservaDto> CrearAsync(CrearReservaDto dto)
    {
        var estudianteExiste = await _estudianteRepository.GetByIdAsync(dto.EstudianteId);
        if (estudianteExiste == null)
            throw new ReservaException($"Estudiante con ID {dto.EstudianteId} no encontrado");

        var laboratorioExiste = await _laboratorioRepository.GetByIdAsync(dto.LaboratorioId);
        if (laboratorioExiste == null)
            throw new ReservaException($"Laboratorio con ID {dto.LaboratorioId} no encontrado");

        var reserva = new Reserva
        {
            EstudianteId = dto.EstudianteId,
            LaboratorioId = dto.LaboratorioId,
            ComputadoraId = dto.ComputadoraId,
            FechaReserva = dto.FechaReserva,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin,
            Proposito = dto.Proposito
        };

        await _repository.AddAsync(reserva);
        return ToDto(reserva);
    }

    public async Task ActualizarAsync(int id, ActualizarReservaDto dto)
    {
        var reserva = await _repository.GetByIdAsync(id);
        if (reserva == null)
            throw new ReservaException($"Reserva con ID {id} no encontrada");

        reserva.EstudianteId = dto.EstudianteId;
        reserva.LaboratorioId = dto.LaboratorioId;
        reserva.ComputadoraId = dto.ComputadoraId;
        reserva.FechaReserva = dto.FechaReserva;
        reserva.HoraInicio = dto.HoraInicio;
        reserva.HoraFin = dto.HoraFin;
        reserva.Proposito = dto.Proposito;
        reserva.Estado = Enum.Parse<EstadoReserva>(dto.Estado);

        await _repository.UpdateAsync(reserva);
    }

    public async Task EliminarAsync(int id)
    {
        var reserva = await _repository.GetByIdAsync(id);
        if (reserva == null)
            throw new ReservaException($"Reserva con ID {id} no encontrada");

        await _repository.DeleteAsync(reserva);
    }

    public async Task<IEnumerable<ReservaDto>> ObtenerReservasAsync(DateTime fecha)
    {
        var reservas = await _repository.GetByFechaAsync(fecha);
        return reservas.Select(ToDto);
    }

    public async Task<IEnumerable<ReservaDto>> ObtenerReservasAsync(DateTime fecha, int laboratorioId)
    {
        var reservas = await _repository.GetByFechaYLaboratorioAsync(fecha, laboratorioId);
        return reservas.Select(ToDto);
    }

    public async Task<IEnumerable<ReservaDto>> ObtenerReservasAsync(int laboratorioId, TimeSpan horaInicio, TimeSpan horaFin)
    {
        var reservas = await _repository.GetByLaboratorioYHorarioAsync(laboratorioId, horaInicio, horaFin);
        return reservas.Select(ToDto);
    }
}