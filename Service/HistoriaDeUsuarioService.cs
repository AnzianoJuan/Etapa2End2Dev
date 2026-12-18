using System.Net;
using End2Dev.Etapa2.Models;
using EtapaDosAPI.DTOs;
using EtapaDosAPI.Models;
using EtapaDosAPI.Repositories;
using EtapaDosAPI.Utils.Respuestas;

namespace EtapaDosAPI.Services;

public class HistoriaDeUsuarioService
{
    private readonly IRepository<HistoriaDeUsuario> _historiaRepo;
    private readonly ProyectosService _proyectosService;
    private readonly ColaboracionesService _colaboracionesService;

    public HistoriaDeUsuarioService(
        IRepository<HistoriaDeUsuario> historiaRepo,
        ProyectosService proyectosService,
        ColaboracionesService colaboracionesService)
    {
        _historiaRepo = historiaRepo;
        _proyectosService = proyectosService;
        _colaboracionesService = colaboracionesService;
    }

    public async Task<HistoriaResponseDto> CrearHistoriaDeUsuarioAsync(CrearHistoriaDto dto, int idUsuarioSolicitante)
    {
        await _proyectosService.ObtenerProyectoPorId(dto.IdProyecto);
        await _colaboracionesService.ValidarPertenencia(dto.IdProyecto, idUsuarioSolicitante);

        if (dto.IdResponsable.HasValue)
            await _colaboracionesService.ValidarResponsableEsColaborador(dto.IdProyecto, dto.IdResponsable.Value);

        var historia = new HistoriaDeUsuario
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Prioridad = dto.Prioridad,
            Estado = EstadoHistoria.BACKLOG,
            IdProyecto = dto.IdProyecto,
            IdResponsable = dto.IdResponsable,
            Archivada = false,
            FechaUltimaActualizacion = DateTime.UtcNow,
            CriteriosAceptacion = dto.CriteriosAceptacion
                .Where(desc => !string.IsNullOrWhiteSpace(desc))
                .Select(desc => new CriterioDeAceptacion
                {
                    Descripcion = desc.Trim(),
                    Cumplido = false
                })
                .ToList()
        };

        var creada = await _historiaRepo.CrearUno(historia);

        return MapearAResponseDto(creada);
    }

    public async Task<List<HistoriaResumenDTO>> ObtenerHistoriasDeUsuarioPorProyecto(int idProyecto, int idUsuarioSolicitante)
    {
        await _proyectosService.ObtenerProyectoPorId(idProyecto);
        await _colaboracionesService.ValidarPertenencia(idProyecto, idUsuarioSolicitante);

        var historias = await _historiaRepo.ObtenerTodos(
            h => h.IdProyecto == idProyecto
        );

        return historias
            .OrderBy(h => h.Id)
            .Select((h, index) => new HistoriaResumenDTO
            {
                NumeroEnProyecto = index + 1,
                Titulo = h.Titulo,
                Prioridad = h.Prioridad,
                Estado = h.Estado,
                IdResponsable = h.IdResponsable
            })
            .ToList();
    }

    public async Task<HistoriaResponseDto> ObtenerDetalleHistoriaDeUsuarioPorId(int idHistoria, int idUsuarioSolicitante)
    {
        var historia = await _historiaRepo.ObtenerUno(
            h => h.Id == idHistoria,
            includes: [h => h.CriteriosAceptacion]
        );
        if (historia is null)
            throw new RespuestaError("La historia de usuario no existe.", HttpStatusCode.NotFound);

        await _proyectosService.ObtenerProyectoPorId(historia.IdProyecto);
        await _colaboracionesService.ValidarPertenencia(historia.IdProyecto, idUsuarioSolicitante);

        return MapearAResponseDto(historia);
    }

    private static HistoriaResponseDto MapearAResponseDto(HistoriaDeUsuario historia) => new()
    {
        Id = historia.Id,
        Titulo = historia.Titulo,
        Descripcion = historia.Descripcion,
        Prioridad = historia.Prioridad,
        Estado = historia.Estado,
        IdProyecto = historia.IdProyecto,
        IdResponsable = historia.IdResponsable,
        Archivada = historia.Archivada,
        FechaCierre = historia.FechaCierre,
        FechaUltimaActualizacion = historia.FechaUltimaActualizacion,
        CriteriosAceptacion = historia.CriteriosAceptacion
            .Select(c => new CriterioResponseDto
            {
                Id = c.Id,
                Descripcion = c.Descripcion,
                Cumplido = c.Cumplido
            })
            .ToList()
    };
}