namespace LabReservation.Infrastructure.Models;

public class ComputadoraModel
{
	public int Id { get; set; }
	public string Numero { get; set; } = string.Empty;
	public string Marca { get; set; } = string.Empty;
	public bool EstaDisponible { get; set; } = true;
	public int LaboratorioId { get; set; }
}