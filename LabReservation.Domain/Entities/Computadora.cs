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

    public Computadora() { }

    public Computadora(string numero, int laboratorioId)
    {
        Numero = numero;
        LaboratorioId = laboratorioId;
    }

    public Computadora(string numero, string marca, int laboratorioId, bool estaDisponible)
    {
        Numero = numero;
        Marca = marca;
        LaboratorioId = laboratorioId;
        EstaDisponible = estaDisponible;
    }

    public override bool EsValida()
    {
        return !string.IsNullOrWhiteSpace(Numero)
            && LaboratorioId > 0;
    }

    public override string ObtenerDescripcion()
    {
        return $"Computadora {Numero} ({Marca}) - Lab {LaboratorioId} - {(EstaDisponible ? "Disponible" : "No disponible")}";
    }
}