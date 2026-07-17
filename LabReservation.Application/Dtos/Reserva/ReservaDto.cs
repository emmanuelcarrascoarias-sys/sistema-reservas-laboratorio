using LabReservation.Application.Dtos;

namespace LabReservation.Application.Dtos.Reserva;

public class ReservaDto : DtoBase
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int LaboratorioId { get; set; }
    public int? ComputadoraId { get; set; }
    public DateTime FechaReserva { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Proposito { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}