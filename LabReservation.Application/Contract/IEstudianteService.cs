using LabReservation.Application.Dtos.Estudiante;

namespace LabReservation.Application.Contract;

public interface IEstudianteService
{
	Task<IEnumerable<EstudianteDto>> ObtenerTodosAsync();
	Task<EstudianteDto?> ObtenerPorIdAsync(int id);
	Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto);
	Task ActualizarAsync(int id, ActualizarEstudianteDto dto);
	Task EliminarAsync(int id);
}