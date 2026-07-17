using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Computadora;

public class CrearComputadoraDto : DtoBase
{
    public string Numero { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public bool EstaDisponible { get; set; } = true;
    public int LaboratorioId { get; set; }
}