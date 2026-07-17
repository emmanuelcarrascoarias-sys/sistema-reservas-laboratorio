using LabReservation.Application.Dtos.Laboratorio;

namespace LabReservation.Application.Contract;

public interface ILaboratorioService
{
	Task<IEnumerable<LaboratorioDto>> ObtenerTodosAsync();
	Task<LaboratorioDto?> ObtenerPorIdAsync(int id);
	Task<LaboratorioDto> CrearAsync(CrearLaboratorioDto dto);
	Task ActualizarAsync(int id, ActualizarLaboratorioDto dto);
	Task EliminarAsync(int id);
}