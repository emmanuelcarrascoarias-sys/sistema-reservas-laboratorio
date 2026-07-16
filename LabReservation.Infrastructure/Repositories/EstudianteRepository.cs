using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Context;
using LabReservation.Infrastructure.Core;
using LabReservation.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabReservation.Infrastructure.Repositories;

public class EstudianteRepository : BaseRepository<Estudiante>, IEstudianteRepository
{
	public EstudianteRepository(LabReservationContext context) : base(context)
	{
	}

	public async Task<Estudiante?> GetByMatriculaAsync(string matricula)
	{
		return await _dbSet.FirstOrDefaultAsync(e => e.Matricula == matricula);
	}

	public async Task<bool> ExisteMatriculaAsync(string matricula)
	{
		return await _dbSet.AnyAsync(e => e.Matricula == matricula);
	}
}