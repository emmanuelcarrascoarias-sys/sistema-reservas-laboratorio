namespace LabReservation.Infrastructure.Models;

public class ReservaModel
{
	public int Id { get; set; }
	public int EstudianteId { get; set; }
	public int LaboratorioId { get; set; }
	public int? ComputadoraId { get; set; }
	public DateTime FechaReserva { get; set; }
	public TimeSpan HoraInicio { get; set; }
	public TimeSpan HoraFin { get; set; }
	public string Proposito { get; set; } = string.Empty;
	public string Estado { get; set; } = "Pendiente";
}