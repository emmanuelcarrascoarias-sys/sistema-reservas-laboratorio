namespace LabReservation.Domain.Core;

public abstract class BaseEntity
{
	public int Id { get; set; }
	public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

	public abstract bool EsValida();

	public virtual string ObtenerDescripcion()
	{
		return $"{this.GetType().Name} (ID: {Id}, Creado: {CreadoEn:dd/MM/yyyy HH:mm})";
	}
}
