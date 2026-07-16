using LabReservation.Domain.Entities;
using LabReservation.Domain.Repository;

namespace LabReservation.Infrastructure.Interfaces;

public interface IEstudianteRepository : IBaseRepository<Estudiante>
{
	Task<Estudiante?> GetByMatriculaAsync(string matricula);
	Task<bool> ExisteMatriculaAsync(string matricula);
}