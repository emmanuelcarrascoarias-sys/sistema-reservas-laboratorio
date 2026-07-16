using LabReservation.Domain.Core;

namespace LabReservation.Domain.Entities;

public class Computadora : BaseEntity
{
	public string Numero { get; set; } = string.Empty;
	public string Marca { get; set; } = string.Empty;
	public bool EstaDisponible { get; set; } = true;

	public int LaboratorioId { get; set; }
	public Laboratorio? Laboratorio { get; set; }

	public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}