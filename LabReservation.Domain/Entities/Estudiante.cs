using LabReservation.Domain.Core;

namespace LabReservation.Domain.Entities;

public class Estudiante : BaseEntity
{
	public string NombreCompleto { get; set; } = string.Empty;
	public string Matricula { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Carrera { get; set; } = string.Empty;

	public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}