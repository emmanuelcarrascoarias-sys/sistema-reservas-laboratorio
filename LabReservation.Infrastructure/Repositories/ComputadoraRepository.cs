using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Context;
using LabReservation.Infrastructure.Core;
using LabReservation.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabReservation.Infrastructure.Repositories;

public class ComputadoraRepository : BaseRepository<Computadora>, IComputadoraRepository
{
	public ComputadoraRepository(LabReservationContext context) : base(context)
	{
	}

	public async Task<IEnumerable<Computadora>> GetByLaboratorioAsync(int laboratorioId)
	{
		return await _dbSet
			.Where(c => c.LaboratorioId == laboratorioId)
			.ToListAsync();
	}

	public async Task<IEnumerable<Computadora>> GetDisponiblesAsync()
	{
		return await _dbSet.Where(c => c.EstaDisponible).ToListAsync();
	}
}