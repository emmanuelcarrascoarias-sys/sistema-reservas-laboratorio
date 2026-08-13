using System.ComponentModel.DataAnnotations;
using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Reserva;

public class ActualizarReservaDto : DtoBase
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un estudiante valido.")]
    public int EstudianteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un laboratorio valido.")]
    public int LaboratorioId { get; set; }

    public int? ComputadoraId { get; set; }

    [Required(ErrorMessage = "La fecha de la reserva es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime FechaReserva { get; set; }

    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    public TimeSpan HoraInicio { get; set; }

    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    public TimeSpan HoraFin { get; set; }

    [Required(ErrorMessage = "El proposito de la reserva es obligatorio.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "El proposito debe tener entre 5 y 300 caracteres.")]
    public string Proposito { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado de la reserva es obligatorio. Use: Pendiente, Confirmada, Cancelada, Completada.")]
    public string Estado { get; set; } = string.Empty;
}
