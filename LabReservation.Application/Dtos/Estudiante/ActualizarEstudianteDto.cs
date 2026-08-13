using System.ComponentModel.DataAnnotations;
using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Estudiante;

public class ActualizarEstudianteDto : DtoBase
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre completo debe tener entre 3 y 150 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La matricula es obligatoria.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "La matricula debe tener entre 3 y 20 caracteres.")]
    public string Matricula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electronico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electronico no tiene un formato valido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La carrera es obligatoria.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "La carrera debe tener entre 3 y 100 caracteres.")]
    public string Carrera { get; set; } = string.Empty;
}
