using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Context;
using LabReservation.Infrastructure.Core;
using LabReservation.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabReservation.Infrastructure.Repositories;

public class LaboratorioRepository : BaseRepository<Laboratorio>, ILaboratorioRepository
{
	public LaboratorioRepository(LabReservationContext context) : base(context)
	{
	}

	public async Task<IEnumerable<Laboratorio>> GetDisponiblesAsync()
	{
		return await _dbSet.Where(l => l.EstaDisponible).ToListAsync();
	}

	public async Task<Laboratorio?> GetConComputadorasAsync(int id)
	{
		return await _dbSet
			.Include(l => l.Computadoras)
			.FirstOrDefaultAsync(l => l.Id == id);
	}
}