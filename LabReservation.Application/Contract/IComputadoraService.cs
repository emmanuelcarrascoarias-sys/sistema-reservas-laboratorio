using LabReservation.Application.Dtos.Computadora;

namespace LabReservation.Application.Contract;

public interface IComputadoraService
{
    Task<IEnumerable<ComputadoraDto>> ObtenerTodosAsync();
    Task<IEnumerable<ComputadoraDto>> ObtenerPorLaboratorioAsync(int laboratorioId);
    Task<ComputadoraDto?> ObtenerPorIdAsync(int id);
    Task<ComputadoraDto> CrearAsync(CrearComputadoraDto dto);
    Task ActualizarAsync(int id, ActualizarComputadoraDto dto);
    Task EliminarAsync(int id);
}