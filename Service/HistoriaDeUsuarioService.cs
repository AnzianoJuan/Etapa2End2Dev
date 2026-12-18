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
    private readonly IRepository<Proyecto> _proyectoRepo;
    private readonly IRepository<Colaboracion> _colaboracionRepo;

    public HistoriaDeUsuarioService(
        IRepository<HistoriaDeUsuario> historiaRepo,
        IRepository<Proyecto> proyectoRepo,
        IRepository<Colaboracion> colaboracionRepo)
    {
        _historiaRepo = historiaRepo;
        _proyectoRepo = proyectoRepo;
        _colaboracionRepo = colaboracionRepo;
    }

    public async Task<HistoriaResponseDto> CrearHistoriaDeUsuarioAsync(CrearHistoriaDto dto, int idUsuarioSolicitante)
    {
        var proyecto = await _proyectoRepo.ObtenerUno(p => p.Id == dto.IdProyecto);
        if (proyecto is null)
            throw new RespuestaError("El proyecto especificado no existe.", HttpStatusCode.NotFound);

        var colaboracion = await _colaboracionRepo.ObtenerUno(
            c => c.IdProyecto == dto.IdProyecto && c.IdUsuario == idUsuarioSolicitante,
            includes: [c => c.Rol!]
        );

        if (colaboracion is null)
            throw new RespuestaError("El usuario no pertenece al proyecto.", HttpStatusCode.Forbidden);

        if (dto.IdResponsable.HasValue)
        {
            var responsableEsColaborador = await _colaboracionRepo.ObtenerUno(
                c => c.IdProyecto == dto.IdProyecto && c.IdUsuario == dto.IdResponsable.Value
            );

            if (responsableEsColaborador is null)
                throw new RespuestaError("El responsable asignado debe ser colaborador del proyecto.", HttpStatusCode.BadRequest);
        }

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
        var proyecto = await _proyectoRepo.ObtenerUno(p => p.Id == idProyecto);
        if (proyecto is null)
            throw new RespuestaError("El proyecto especificado no existe.", HttpStatusCode.NotFound);

        var colaboracion = await _colaboracionRepo.ObtenerUno(
            c => c.IdProyecto == idProyecto && c.IdUsuario == idUsuarioSolicitante
        );
        if (colaboracion is null)
            throw new RespuestaError("El usuario no pertenece al proyecto.", HttpStatusCode.Forbidden);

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

        var proyecto = await _proyectoRepo.ObtenerUno(p => p.Id == historia.IdProyecto);
        if (proyecto is null)
            throw new RespuestaError("El proyecto asociado no existe.", HttpStatusCode.NotFound);

        var colaboracion = await _colaboracionRepo.ObtenerUno(
            c => c.IdProyecto == historia.IdProyecto && c.IdUsuario == idUsuarioSolicitante
        );
        if (colaboracion is null)
            throw new RespuestaError("El usuario no pertenece al proyecto.", HttpStatusCode.Forbidden);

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