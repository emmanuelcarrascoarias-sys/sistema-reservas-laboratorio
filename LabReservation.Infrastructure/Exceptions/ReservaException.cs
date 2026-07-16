namespace LabReservation.Infrastructure.Exceptions;

public class ReservaException : Exception
{
	public ReservaException(string message) : base(message) { }
}

public class ReservaNotFoundException : ReservaException
{
	public ReservaNotFoundException(int id)
		: base($"No se encontró la reserva con Id {id}.") { }
}

public class ReservaHorarioInvalidoException : ReservaException
{
	public ReservaHorarioInvalidoException()
		: base("La hora de fin debe ser mayor a la hora de inicio.") { }
}

public class ReservaSolapadaException : ReservaException
{
	public ReservaSolapadaException()
		: base("Ya existe una reserva que se solapa con el horario solicitado para ese recurso.") { }
}