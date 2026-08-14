using LabReservation.Domain.Core;

namespace LabReservation.Domain.Entities;

public enum TipoLaboratorio
{
    Computo,
    Redes,
    Electronica,
    Multimedia
}

public class Laboratorio : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TipoLaboratorio Tipo { get; set; }
    public int Capacidad { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public bool EstaDisponible { get; set; } = true;

    public ICollection<Computadora> Computadoras { get; set; } = new List<Computadora>();
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public Laboratorio() { }

    public Laboratorio(string nombre, int capacidad)
    {
        Nombre = nombre;
        Capacidad = capacidad;
    }

    public Laboratorio(string nombre, string descripcion, TipoLaboratorio tipo, int capacidad, string ubicacion)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Tipo = tipo;
        Capacidad = capacidad;
        Ubicacion = ubicacion;
        EstaDisponible = true;
    }

    public override bool EsValida()
    {
        return !string.IsNullOrWhiteSpace(Nombre)
            && Capacidad > 0
            && !string.IsNullOrWhiteSpace(Ubicacion);
    }

    public override string ObtenerDescripcion()
    {
        return $"Laboratorio: {Nombre} ({Tipo}) - Capacidad: {Capacidad} - Ubicacion: {Ubicacion}";
    }
}