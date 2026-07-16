using LabReservation.Domain.Core;

namespace LabReservation.Domain.Entities;

public enum EstadoReserva
{
	Pendiente,
	Confirmada,
	Cancelada,
	Completada
}

public class Reserva : BaseEntity
{
	public int EstudianteId { get; set; }
	public Estudiante? Estudiante { get; set; }

	public int LaboratorioId { get; set; }
	public Laboratorio? Laboratorio { get; set; }

	public int? ComputadoraId { get; set; }
	public Computadora? Computadora { get; set; }

	public DateTime FechaReserva { get; set; }
	public TimeSpan HoraInicio { get; set; }
	public TimeSpan HoraFin { get; set; }
	public string Proposito { get; set; } = string.Empty;
	public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
}