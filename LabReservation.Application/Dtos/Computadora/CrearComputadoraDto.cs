using System.ComponentModel.DataAnnotations;
using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Computadora;

public class CrearComputadoraDto : DtoBase
{
    [Required(ErrorMessage = "El numero de la computadora es obligatorio.")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "El numero debe tener entre 1 y 20 caracteres.")]
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca de la computadora es obligatoria.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    public bool EstaDisponible { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un laboratorio valido.")]
    public int LaboratorioId { get; set; }
}
