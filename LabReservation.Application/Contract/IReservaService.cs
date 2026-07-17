using LabReservation.Application.Dtos.Reserva;

namespace LabReservation.Application.Contract;

public interface IReservaService
{
    Task<IEnumerable<ReservaDto>> ObtenerTodosAsync();
    Task<IEnumerable<ReservaDto>> ObtenerPorEstudianteAsync(int estudianteId);
    Task<IEnumerable<ReservaDto>> ObtenerPorLaboratorioAsync(int laboratorioId);
    Task<ReservaDto?> ObtenerPorIdAsync(int id);
    Task<ReservaDto> CrearAsync(CrearReservaDto dto);
    Task ActualizarAsync(int id, ActualizarReservaDto dto);
    Task EliminarAsync(int id);
}