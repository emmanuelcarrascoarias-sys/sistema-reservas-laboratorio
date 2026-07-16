namespace LabReservation.Infrastructure.Exceptions;

public class EstudianteException : Exception
{
	public EstudianteException(string message) : base(message) { }
}

public class EstudianteNotFoundException : EstudianteException
{
	public EstudianteNotFoundException(int id)
		: base($"No se encontró el estudiante con Id {id}.") { }
}

public class MatriculaDuplicadaException : EstudianteException
{
	public MatriculaDuplicadaException(string matricula)
		: base($"Ya existe un estudiante registrado con la matrícula '{matricula}'.") { }
}