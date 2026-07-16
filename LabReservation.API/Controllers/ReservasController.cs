using LabReservation.Domain.Entities;
using LabReservation.Infrastructure.Exceptions;
using LabReservation.Infrastructure.Interfaces;
using LabReservation.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaRepository _repository;
    private readonly IEstudianteRepository _estudianteRepository;
    private readonly ILaboratorioRepository _laboratorioRepository;
    private readonly IComputadoraRepository _computadoraRepository;

    public ReservasController(
        IReservaRepository repository,
        IEstudianteRepository estudianteRepository,
        ILaboratorioRepository laboratorioRepository,
        IComputadoraRepository computadoraRepository)
    {
        _repository = repository;
        _estudianteRepository = estudianteRepository;
        _laboratorioRepository = laboratorioRepository;
        _computadoraRepository = computadoraRepository;
    }

    private static ReservaModel ToModel(Reserva r) => new()
    {
        Id = r.Id,
        EstudianteId = r.EstudianteId,
        LaboratorioId = r.LaboratorioId,
        ComputadoraId = r.ComputadoraId,
        FechaReserva = r.FechaReserva,
        HoraInicio = r.HoraInicio,
        HoraFin = r.HoraFin,
        Proposito = r.Proposito,
        Estado = r.Estado.ToString()
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaModel>>> GetAll()
    {
        var reservas = await _repository.GetAllAsync();
        return Ok(reservas.Select(ToModel));
    }

    [HttpGet("estudiante/{estudianteId:int}")]
    public async Task<ActionResult<IEnumerable<ReservaModel>>> GetByEstudiante(int estudianteId)
    {
        var reservas = await _repository.GetByEstudianteAsync(estudianteId);
        return Ok(reservas.Select(ToModel));
    }

    [HttpGet("laboratorio/{laboratorioId:int}")]
    public async Task<ActionResult<IEnumerable<ReservaModel>>> GetByLaboratorio(int laboratorioId)
    {
        var reservas = await _repository.GetByLaboratorioAsync(laboratorioId);
        return Ok(reservas.Select(ToModel));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaModel>> GetById(int id)
    {
        var reserva = await _repository.GetByIdAsync(id);
        if (reserva is null)
            return NotFound(new ReservaNotFoundException(id).Message);

        return Ok(ToModel(reserva));
    }

    [HttpPost]
    public async Task<ActionResult<ReservaModel>> Create(ReservaModel model)
    {
        var validacion = await ValidarAsync(model, reservaIdAExcluir: null);
        if (validacion is not null) return validacion;

        var estadoTexto = string.IsNullOrWhiteSpace(model.Estado)
            ? EstadoReserva.Pendiente.ToString()
            : model.Estado;

        if (!Enum.TryParse<EstadoReserva>(estadoTexto, true, out var estado))
            return BadRequest("Estado de reserva no válido. Use: Pendiente, Confirmada, Cancelada, Completada.");

        var reserva = new Reserva
        {
            EstudianteId = model.EstudianteId,
            LaboratorioId = model.LaboratorioId,
            ComputadoraId = model.ComputadoraId,
            FechaReserva = model.FechaReserva,
            HoraInicio = model.HoraInicio,
            HoraFin = model.HoraFin,
            Proposito = model.Proposito,
            Estado = estado
        };

        await _repository.AddAsync(reserva);
        var resultado = ToModel(reserva);

        return CreatedAtAction(nameof(GetById), new { id = resultado.Id }, resultado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ReservaModel model)
    {
        var reserva = await _repository.GetByIdAsync(id);
        if (reserva is null)
            return NotFound(new ReservaNotFoundException(id).Message);

        var validacion = await ValidarAsync(model, reservaIdAExcluir: id);
        if (validacion is not null) return validacion;

        if (!Enum.TryParse<EstadoReserva>(model.Estado, true, out var estado))
            return BadRequest("Estado de reserva no válido. Use: Pendiente, Confirmada, Cancelada, Completada.");

        reserva.EstudianteId = model.EstudianteId;
        reserva.LaboratorioId = model.LaboratorioId;
        reserva.ComputadoraId = model.ComputadoraId;
        reserva.FechaReserva = model.FechaReserva;
        reserva.HoraInicio = model.HoraInicio;
        reserva.HoraFin = model.HoraFin;
        reserva.Proposito = model.Proposito;
        reserva.Estado = estado;

        await _repository.UpdateAsync(reserva);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _repository.ExistsAsync(id))
            return NotFound(new ReservaNotFoundException(id).Message);

        await _repository.DeleteAsync(id);
        return NoContent();
    }

    private async Task<ActionResult?> ValidarAsync(ReservaModel model, int? reservaIdAExcluir)
    {
        if (!await _estudianteRepository.ExistsAsync(model.EstudianteId))
            return BadRequest(new EstudianteNotFoundException(model.EstudianteId).Message);

        if (!await _laboratorioRepository.ExistsAsync(model.LaboratorioId))
            return BadRequest(new LaboratorioNotFoundException(model.LaboratorioId).Message);

        if (model.ComputadoraId.HasValue &&
            !await _computadoraRepository.ExistsAsync(model.ComputadoraId.Value))
            return BadRequest(new ComputadoraNotFoundException(model.ComputadoraId.Value).Message);

        if (model.HoraFin <= model.HoraInicio)
            return BadRequest(new ReservaHorarioInvalidoException().Message);

        var haySolapamiento = await _repository.ExisteSolapamientoAsync(
            model.LaboratorioId,
            model.ComputadoraId,
            model.FechaReserva,
            model.HoraInicio,
            model.HoraFin,
            reservaIdAExcluir);

        if (haySolapamiento)
            return Conflict(new ReservaSolapadaException().Message);

        return null;
    }
}