using LabReservation.Domain.Entities;
using LabReservation.Domain.Repository;

namespace LabReservation.Infrastructure.Interfaces;

public interface ILaboratorioRepository : IBaseRepository<Laboratorio>
{
	Task<IEnumerable<Laboratorio>> GetDisponiblesAsync();
	Task<Laboratorio?> GetConComputadorasAsync(int id);
}