using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Context;
using LabReservation.Infrastructure.Core;
using LabReservation.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabReservation.Infrastructure.Repositories;

public class ReservaRepository : BaseRepository<Reserva>, IReservaRepository
{
    public ReservaRepository(LabReservationContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Reserva>> GetByEstudianteAsync(int estudianteId)
    {
        return await _dbSet
            .Where(r => r.EstudianteId == estudianteId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByLaboratorioAsync(int laboratorioId)
    {
        return await _dbSet
            .Where(r => r.LaboratorioId == laboratorioId)
            .ToListAsync();
    }

    public async Task<bool> ExisteSolapamientoAsync(
        int laboratorioId,
        int? computadoraId,
        DateTime fechaReserva,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        int? reservaIdAExcluir = null)
    {
        var query = _dbSet.Where(r =>
            r.LaboratorioId == laboratorioId &&
            r.ComputadoraId == computadoraId &&
            r.FechaReserva.Date == fechaReserva.Date &&
            r.Estado != EstadoReserva.Cancelada &&
            r.HoraInicio < horaFin &&
            horaInicio < r.HoraFin);

        if (reservaIdAExcluir.HasValue)
        {
            query = query.Where(r => r.Id != reservaIdAExcluir.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByFechaAsync(DateTime fecha)
    {
        return await _dbSet
            .Where(r => r.FechaReserva.Date == fecha.Date)
            .OrderBy(r => r.HoraInicio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByFechaYLaboratorioAsync(DateTime fecha, int laboratorioId)
    {
        return await _dbSet
            .Where(r => r.FechaReserva.Date == fecha.Date && r.LaboratorioId == laboratorioId)
            .OrderBy(r => r.HoraInicio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByLaboratorioYHorarioAsync(
        int laboratorioId,
        TimeSpan horaInicio,
        TimeSpan horaFin)
    {
        return await _dbSet
            .Where(r => r.LaboratorioId == laboratorioId &&
                        r.HoraInicio >= horaInicio &&
                        r.HoraFin <= horaFin)
            .OrderBy(r => r.FechaReserva)
            .ThenBy(r => r.HoraInicio)
            .ToListAsync();
    }
}