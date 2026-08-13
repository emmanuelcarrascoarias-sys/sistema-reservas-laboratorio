using System.ComponentModel.DataAnnotations;
using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Laboratorio;

public class CrearLaboratorioDto : DtoBase
{
    [Required(ErrorMessage = "El nombre del laboratorio es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripcion no puede superar los 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de laboratorio es obligatorio. Use: Computo, Redes, Electronica, Multimedia.")]
    public string Tipo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La capacidad debe ser mayor a 0.")]
    public int Capacidad { get; set; }

    [Required(ErrorMessage = "La ubicacion del laboratorio es obligatoria.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "La ubicacion debe tener entre 3 y 150 caracteres.")]
    public string Ubicacion { get; set; } = string.Empty;

    public bool EstaDisponible { get; set; } = true;
}
