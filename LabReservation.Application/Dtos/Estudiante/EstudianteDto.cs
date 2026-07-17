using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Estudiante;

public class EstudianteDto : DtoBase
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
}