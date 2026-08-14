using LabReservation.Domain.Entities;
using LabReservation.Domain.Repository;

namespace LabReservation.Infrastructure.Interfaces;

public interface IReservaRepository : IBaseRepository<Reserva>
{
    Task<IEnumerable<Reserva>> GetByEstudianteAsync(int estudianteId);
    Task<IEnumerable<Reserva>> GetByLaboratorioAsync(int laboratorioId);

    Task<bool> ExisteSolapamientoAsync(
        int laboratorioId,
        int? computadoraId,
        DateTime fechaReserva,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        int? reservaIdAExcluir = null);

    Task<IEnumerable<Reserva>> GetByFechaAsync(DateTime fecha);

    Task<IEnumerable<Reserva>> GetByFechaYLaboratorioAsync(DateTime fecha, int laboratorioId);

    Task<IEnumerable<Reserva>> GetByLaboratorioYHorarioAsync(
        int laboratorioId,
        TimeSpan horaInicio,
        TimeSpan horaFin);
}