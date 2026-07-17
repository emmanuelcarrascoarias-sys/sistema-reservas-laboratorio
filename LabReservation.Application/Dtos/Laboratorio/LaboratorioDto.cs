

using LabReservation.Application.Dtos;
namespace LabReservation.Application.Dtos.Laboratorio;

public class LaboratorioDto : DtoBase
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public bool EstaDisponible { get; set; }
} 