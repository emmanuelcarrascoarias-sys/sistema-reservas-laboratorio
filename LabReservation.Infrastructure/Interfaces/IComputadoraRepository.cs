using LabReservation.Domain.Entities;
using LabReservation.Domain.Repository;

namespace LabReservation.Infrastructure.Interfaces;

public interface IComputadoraRepository : IBaseRepository<Computadora>
{
	Task<IEnumerable<Computadora>> GetByLaboratorioAsync(int laboratorioId);
	Task<IEnumerable<Computadora>> GetDisponiblesAsync();
}