using LabReservation.Application.Contract;
using LabReservation.Application.Dtos.Laboratorio;
using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LabReservation.Application.Service;

public class LaboratorioService : ILaboratorioService
{
    private readonly ILaboratorioRepository _repository;

    public LaboratorioService(ILaboratorioRepository repository)
    {
        _repository = repository;
    }

    private static LaboratorioDto ToDto(Laboratorio l) => new()
    {
        Id = l.Id,
        Nombre = l.Nombre,
        Descripcion = l.Descripcion,
        Tipo = l.Tipo.ToString(),
        Capacidad = l.Capacidad,
        Ubicacion = l.Ubicacion,
        EstaDisponible = l.EstaDisponible
    };

    public async Task<IEnumerable<LaboratorioDto>> ObtenerTodosAsync()
    {
        var laboratorios = await _repository.GetAllAsync();
        return laboratorios.Select(ToDto);
    }

    public async Task<LaboratorioDto?> ObtenerPorIdAsync(int id)
    {
        var laboratorio = await _repository.GetByIdAsync(id);
        return laboratorio is null ? null : ToDto(laboratorio);
    }

    public async Task<LaboratorioDto> CrearAsync(CrearLaboratorioDto dto)
    {
        var tipo = ValidarYObtenerTipo(dto.Nombre, dto.Capacidad, dto.Ubicacion, dto.Tipo);

        var laboratorio = new Laboratorio
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion?.Trim() ?? string.Empty,
            Tipo = tipo,
            Capacidad = dto.Capacidad,
            Ubicacion = dto.Ubicacion.Trim(),
            EstaDisponible = dto.EstaDisponible
        };

        await _repository.AddAsync(laboratorio);
        return ToDto(laboratorio);
    }

    public async Task ActualizarAsync(int id, ActualizarLaboratorioDto dto)
    {
        var laboratorio = await _repository.GetByIdAsync(id)
            ?? throw new LaboratorioNotFoundException(id);

        var tipo = ValidarYObtenerTipo(dto.Nombre, dto.Capacidad, dto.Ubicacion, dto.Tipo);

        laboratorio.Nombre = dto.Nombre.Trim();
        laboratorio.Descripcion = dto.Descripcion?.Trim() ?? string.Empty;
        laboratorio.Tipo = tipo;
        laboratorio.Capacidad = dto.Capacidad;
        laboratorio.Ubicacion = dto.Ubicacion.Trim();
        laboratorio.EstaDisponible = dto.EstaDisponible;

        await _repository.UpdateAsync(laboratorio);
    }

    public async Task EliminarAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new LaboratorioNotFoundException(id);

        await _repository.DeleteAsync(id);
    }

    private static TipoLaboratorio ValidarYObtenerTipo(string nombre, int capacidad, string ubicacion, string tipoTexto)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new LaboratorioException("El nombre del laboratorio es obligatorio.");

        if (nombre.Trim().Length < 3)
            throw new LaboratorioException("El nombre del laboratorio debe tener al menos 3 caracteres.");

        if (capacidad <= 0)
            throw new LaboratorioException("La capacidad debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(ubicacion))
            throw new LaboratorioException("La ubicacion del laboratorio es obligatoria.");

        var tipoNormalizado = QuitarTildes(tipoTexto);
        if (!Enum.TryParse<TipoLaboratorio>(tipoNormalizado, true, out var tipo))
            throw new LaboratorioException("Tipo de laboratorio no valido. Use: Computo, Redes, Electronica, Multimedia.");

        return tipo;
    }

    private static string QuitarTildes(string texto)
    {
        var normalizado = texto.Normalize(NormalizationForm.FormD);
        var chars = normalizado.Where(c =>
            CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        return new string(chars.ToArray()).Normalize(NormalizationForm.FormC);
    }
}
