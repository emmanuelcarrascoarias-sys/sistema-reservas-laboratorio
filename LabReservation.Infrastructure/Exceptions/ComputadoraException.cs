namespace LabReservation.Infrastructure.Exceptions;

public class ComputadoraException : Exception
{
	public ComputadoraException(string message) : base(message) { }
}

public class ComputadoraNotFoundException : ComputadoraException
{
	public ComputadoraNotFoundException(int id)
		: base($"No se encontró la computadora con Id {id}.") { }
}

public class ComputadoraNoDisponibleException : ComputadoraException
{
	public ComputadoraNoDisponibleException(int id)
		: base($"La computadora con Id {id} no está disponible actualmente.") { }
}