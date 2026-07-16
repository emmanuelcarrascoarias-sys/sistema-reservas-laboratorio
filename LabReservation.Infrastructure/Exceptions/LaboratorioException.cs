namespace LabReservation.Infrastructure.Exceptions;

public class LaboratorioException : Exception
{
	public LaboratorioException(string message) : base(message) { }
}

public class LaboratorioNotFoundException : LaboratorioException
{
	public LaboratorioNotFoundException(int id)
		: base($"No se encontró el laboratorio con Id {id}.") { }
}

public class LaboratorioNoDisponibleException : LaboratorioException
{
	public LaboratorioNoDisponibleException(int id)
		: base($"El laboratorio con Id {id} no está disponible actualmente.") { }
}