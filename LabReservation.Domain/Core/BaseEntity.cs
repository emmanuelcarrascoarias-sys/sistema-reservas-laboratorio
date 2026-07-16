namespace LabReservation.Domain.Core;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}