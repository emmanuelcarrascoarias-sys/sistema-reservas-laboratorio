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

	public Reserva() { }

	public Reserva(int estudianteId, int laboratorioId, DateTime fechaReserva, string proposito)
	{
		EstudianteId = estudianteId;
		LaboratorioId = laboratorioId;
		FechaReserva = fechaReserva;
		Proposito = proposito;
		Estado = EstadoReserva.Pendiente;
	}

	public Reserva(int estudianteId, int laboratorioId, DateTime fechaReserva, TimeSpan horaInicio, TimeSpan horaFin, string proposito)
	{
		EstudianteId = estudianteId;
		LaboratorioId = laboratorioId;
		FechaReserva = fechaReserva;
		HoraInicio = horaInicio;
		HoraFin = horaFin;
		Proposito = proposito;
		Estado = EstadoReserva.Pendiente;
	}

	public Reserva(int estudianteId, int laboratorioId, int? computadoraId, DateTime fechaReserva, TimeSpan horaInicio, TimeSpan horaFin, string proposito)
	{
		EstudianteId = estudianteId;
		LaboratorioId = laboratorioId;
		ComputadoraId = computadoraId;
		FechaReserva = fechaReserva;
		HoraInicio = horaInicio;
		HoraFin = horaFin;
		Proposito = proposito;
		Estado = EstadoReserva.Pendiente;
	}

	public override bool EsValida()
	{
		return EstudianteId > 0
			&& LaboratorioId > 0
			&& HoraFin > HoraInicio
			&& !string.IsNullOrWhiteSpace(Proposito);
	}

	public override string ObtenerDescripcion()
	{
		return $"Reserva #{Id} - Estudiante {EstudianteId} en Laboratorio {LaboratorioId} ({FechaReserva:dd/MM/yyyy})";
	}
}
