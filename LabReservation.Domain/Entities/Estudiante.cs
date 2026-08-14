using LabReservation.Domain.Core;

namespace LabReservation.Domain.Entities;

public class Estudiante : BaseEntity
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public Estudiante() { }

    public Estudiante(string nombreCompleto, string matricula)
    {
        NombreCompleto = nombreCompleto;
        Matricula = matricula;
    }

    public Estudiante(string nombreCompleto, string matricula, string email, string carrera)
    {
        NombreCompleto = nombreCompleto;
        Matricula = matricula;
        Email = email;
        Carrera = carrera;
    }

    public override bool EsValida()
    {
        return !string.IsNullOrWhiteSpace(NombreCompleto)
            && !string.IsNullOrWhiteSpace(Matricula)
            && Email.Contains('@');
    }

    public override string ObtenerDescripcion()
    {
        return $"Estudiante: {NombreCompleto} - Matricula: {Matricula} ({Carrera})";
    }
}