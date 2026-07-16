using LabReservation.Domain.Entities;
using LabReservation.Domain.Repository;

namespace LabReservation.Infrastructure.Interfaces;

public interface IReservaRepository : IBaseRepository<Reserva>
{
	Task<IEnumerable<Reserva>> GetByEstudianteAsync(int estudianteId);
	Task<IEnumerable<Reserva>> GetByLaboratorioAsync(int laboratorioId);

	/// <summary>
	/// Verifica si ya existe una reserva activa que se solape en el mismo
	/// laboratorio/computadora, fecha y rango horario indicado.
	/// </summary>
	Task<bool> ExisteSolapamientoAsync(
		int laboratorioId,
		int? computadoraId,
		DateTime fechaReserva,
		TimeSpan horaInicio,
		TimeSpan horaFin,
		int? reservaIdAExcluir = null);
}