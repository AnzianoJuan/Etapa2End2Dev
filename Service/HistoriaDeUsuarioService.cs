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
    private readonly CriteriosAceptacionService _criteriosService;

    public HistoriaDeUsuarioService(
        IRepository<HistoriaDeUsuario> historiaRepo,
        ProyectosService proyectosService,
        ColaboracionesService colaboracionesService,
        CriteriosAceptacionService criteriosService)
    {
        _historiaRepo = historiaRepo;
        _proyectosService = proyectosService;
        _colaboracionesService = colaboracionesService;
        _criteriosService = criteriosService;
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
            FechaUltimaActualizacion = DateTime.UtcNow
        };

        var creada = await _historiaRepo.CrearUno(historia);

        var criteriosCreados = new List<CriterioResponseDto>();
        foreach (var desc in dto.CriteriosAceptacion.Where(d => !string.IsNullOrWhiteSpace(d)))
        {
            var criterio = await _criteriosService.CrearCriterio(creada.Id, desc);
            criteriosCreados.Add(new CriterioResponseDto
            {
                Id = criterio.Id,
                Descripcion = criterio.Descripcion,
                Cumplido = criterio.Cumplido
            });
        }

        var response = MapearAResponseDto(creada);
        response.CriteriosAceptacion = criteriosCreados;
        return response;
    }

    public async Task<HistoriaResponseDto> ActualizarHistoriaDeUsuario(
        int idHistoria,
        ActualizarHistoriaDTO dto,
        int idUsuarioSolicitante)
    {
        var historia = await _historiaRepo.ObtenerUno(
            h => h.Id == idHistoria,
            includes: [h => h.CriteriosAceptacion]
        );
        if (historia is null)
            throw new RespuestaError("La historia de usuario no existe.", HttpStatusCode.NotFound);

        await _proyectosService.ObtenerProyectoPorId(historia.IdProyecto);
        await _colaboracionesService.ValidarPertenencia(historia.IdProyecto, idUsuarioSolicitante);

        if (historia.Archivada)
            throw new RespuestaError(
                "La historia está archivada y es de solo lectura.",
                HttpStatusCode.Conflict
            );

        var idsAEliminar = dto.CriteriosAceptacion
            .Where(c => c.Eliminar && c.Id.HasValue)
            .Select(c => c.Id!.Value)
            .ToHashSet();

        var criteriosRestantes = historia.CriteriosAceptacion
            .Count(c => !idsAEliminar.Contains(c.Id));

        var criteriosNuevos = dto.CriteriosAceptacion
            .Count(c => !c.Eliminar && (!c.Id.HasValue || c.Id.Value == 0) && !string.IsNullOrWhiteSpace(c.Descripcion));

        if (historia.Estado != EstadoHistoria.BACKLOG && (criteriosRestantes + criteriosNuevos) == 0)
            throw new RespuestaError(
                "Una historia en el tablero no puede quedarse sin criterios de aceptación.",
                HttpStatusCode.BadRequest
            );

        if (dto.IdResponsable.HasValue)
            await _colaboracionesService.ValidarResponsableEsColaborador(historia.IdProyecto, dto.IdResponsable.Value);

        historia.Titulo = dto.Titulo.Trim();
        historia.Descripcion = dto.Descripcion.Trim();
        historia.Prioridad = dto.Prioridad;
        historia.IdResponsable = dto.IdResponsable;
        historia.FechaUltimaActualizacion = DateTime.UtcNow;

        await _historiaRepo.ActualizarUno(historia);

        foreach (var item in dto.CriteriosAceptacion)
        {
            if (item.Eliminar)
            {
                if (!item.Id.HasValue)
                    throw new RespuestaError("Para eliminar un criterio debés indicar su Id.", HttpStatusCode.BadRequest);

                await _criteriosService.EliminarCriterio(historia.Id, item.Id.Value);
                historia.CriteriosAceptacion.RemoveAll(c => c.Id == item.Id.Value);
                continue;
            }

            if (item.Id.HasValue && item.Id.Value > 0)
            {
                if (string.IsNullOrWhiteSpace(item.Descripcion))
                    throw new RespuestaError("La descripción del criterio no puede estar vacía.", HttpStatusCode.BadRequest);

                var editado = await _criteriosService.ActualizarCriterio(
                    historia.Id,
                    item.Id.Value,
                    item.Descripcion,
                    item.Cumplido
                );

                var idx = historia.CriteriosAceptacion.FindIndex(c => c.Id == item.Id.Value);
                if (idx >= 0)
                    historia.CriteriosAceptacion[idx] = editado;
                continue;
            }

            if (!string.IsNullOrWhiteSpace(item.Descripcion))
            {
                var creado = await _criteriosService.CrearCriterio(historia.Id, item.Descripcion);
                historia.CriteriosAceptacion.Add(creado);
            }
        }

        var response = MapearAResponseDto(historia);
        response.CriteriosAceptacion = response.CriteriosAceptacion
            .DistinctBy(c => c.Id)
            .ToList();

        return response;
    }

    public async Task<List<HistoriaResumenDTO>> ObtenerHistoriasDeUsuarioPorProyecto(
        int idProyecto,
        int idUsuarioSolicitante)
    {
        await _proyectosService.ObtenerProyectoPorId(idProyecto);
        await _colaboracionesService.ValidarPertenencia(idProyecto, idUsuarioSolicitante);

        var historias = await _historiaRepo.ObtenerTodos(
            h => h.IdProyecto == idProyecto && !h.Archivada
        );

        return historias
            .OrderBy(h => h.Id)
            .Select((h, index) => new HistoriaResumenDTO
            {
                Id = h.Id,
                NumeroEnProyecto = index + 1,
                Titulo = h.Titulo,
                Prioridad = h.Prioridad,
                Estado = h.Estado,
                IdResponsable = h.IdResponsable,
                Archivada = h.Archivada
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

    public async Task<HistoriaResponseDto> MoverHistoriaDeUsuario(
        int idHistoria,
        MoverHistoriaDTO dto,
        int idUsuarioSolicitante)
    {
        var historia = await _historiaRepo.ObtenerUno(
            h => h.Id == idHistoria,
            includes: [h => h.CriteriosAceptacion]
        );
        if (historia is null)
            throw new RespuestaError("La historia de usuario no existe.", HttpStatusCode.NotFound);

        await _proyectosService.ObtenerProyectoPorId(historia.IdProyecto);
        await _colaboracionesService.ValidarPertenencia(historia.IdProyecto, idUsuarioSolicitante);

        // RN-06: archivada es solo lectura (y bloqueamos mover hacia ARCHIVADA/ELIMINADA desde acá)
        if (historia.Archivada)
            throw new RespuestaError(
                "La historia está archivada y no se puede mover.",
                HttpStatusCode.Conflict
            );

        if (dto.NuevoEstado is EstadoHistoria.ARCHIVADA or EstadoHistoria.ELIMINADA)
            throw new RespuestaError(
                "Usá los endpoints correspondientes para archivar o eliminar una historia.",
                HttpStatusCode.BadRequest
            );

        var estadoAnterior = historia.Estado;
        var nuevoEstado = dto.NuevoEstado;

        if (estadoAnterior == nuevoEstado)
            return MapearAResponseDto(historia);

        // RN-02: para salir de BACKLOG hacia cualquier columna del tablero necesita >= 1 criterio
        if (estadoAnterior == EstadoHistoria.BACKLOG &&
            nuevoEstado != EstadoHistoria.BACKLOG &&
            historia.CriteriosAceptacion.Count == 0)
        {
            throw new RespuestaError(
                "La historia necesita al menos un criterio de aceptación para salir del Backlog.",
                HttpStatusCode.BadRequest
            );
        }

        // RN-04: fecha de cierre al entrar o salir de HECHO
        if (nuevoEstado == EstadoHistoria.HECHO && estadoAnterior != EstadoHistoria.HECHO)
            historia.FechaCierre = DateTime.UtcNow;
        else if (estadoAnterior == EstadoHistoria.HECHO && nuevoEstado != EstadoHistoria.HECHO)
            historia.FechaCierre = null;

        historia.Estado = nuevoEstado;
        historia.FechaUltimaActualizacion = DateTime.UtcNow;

        await _historiaRepo.ActualizarUno(historia);

        return MapearAResponseDto(historia);
    }


    public async Task<HistoriaResponseDto> ArchivarHistoriaDeUsuario(
        int idHistoria,
        int idUsuarioSolicitante)
    {
        var historia = await _historiaRepo.ObtenerUno(
            h => h.Id == idHistoria,
            includes: [h => h.CriteriosAceptacion]
        );
        if (historia is null)
            throw new RespuestaError("La historia de usuario no existe.", HttpStatusCode.NotFound);

        await _proyectosService.ObtenerProyectoPorId(historia.IdProyecto);
        await _colaboracionesService.ValidarPertenencia(historia.IdProyecto, idUsuarioSolicitante);

        // Bloquea duplicados (RN-06)
        if (historia.Archivada || historia.Estado == EstadoHistoria.ARCHIVADA)
            throw new RespuestaError(
                "La historia ya está archivada.",
                HttpStatusCode.Conflict
            );

        // RN-05: solo se puede archivar desde HECHO
        if (historia.Estado != EstadoHistoria.HECHO)
            throw new RespuestaError(
                "Solo se pueden archivar historias en estado HECHO.",
                HttpStatusCode.BadRequest
            );

        // RN-04: conserva FechaCierre (si por algún motivo fuera null, la completa)
        historia.FechaCierre ??= DateTime.UtcNow;
        historia.Archivada = true;
        historia.Estado = EstadoHistoria.ARCHIVADA;
        historia.FechaUltimaActualizacion = DateTime.UtcNow;

        await _historiaRepo.ActualizarUno(historia);

        return MapearAResponseDto(historia);
    }

    public async Task<List<HistoriaResumenDTO>> ObtenerHistoriasArchivadasPorProyecto(
        int idProyecto,
        int idUsuarioSolicitante)
    {
        await _proyectosService.ObtenerProyectoPorId(idProyecto);
        await _colaboracionesService.ValidarPertenencia(idProyecto, idUsuarioSolicitante);

        var historias = await _historiaRepo.ObtenerTodos(
            h => h.IdProyecto == idProyecto && (h.Archivada || h.Estado == EstadoHistoria.ARCHIVADA)
        );

        return historias
            .OrderByDescending(h => h.FechaCierre ?? h.FechaUltimaActualizacion)
            .ThenBy(h => h.Id)
            .Select((h, index) => new HistoriaResumenDTO
            {
                Id = h.Id,
                NumeroEnProyecto = index + 1,
                Titulo = h.Titulo,
                Prioridad = h.Prioridad,
                Estado = h.Estado,
                IdResponsable = h.IdResponsable,
                Archivada = true
            })
            .ToList();
    }

    public async Task EliminarHistoriaDeUsuario(int idHistoria, int idUsuarioSolicitante)
    {
        var historia = await _historiaRepo.ObtenerUno(h => h.Id == idHistoria);
        if (historia is null)
            throw new RespuestaError("La historia de usuario no existe.", HttpStatusCode.NotFound);

        await _proyectosService.ObtenerProyectoPorId(historia.IdProyecto);

        // RN-07: eliminación definitiva solo para Administrador (en cualquier estado, incluso archivada)
        await _colaboracionesService.ValidarEsAdministrador(historia.IdProyecto, idUsuarioSolicitante);

        await _historiaRepo.EliminarUno(historia);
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