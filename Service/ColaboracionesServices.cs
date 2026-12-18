using System.Net;
using End2Dev.Etapa2.Models;
using EtapaDosAPI.Models;
using EtapaDosAPI.Repositories;
using EtapaDosAPI.Utils.Respuestas;

namespace EtapaDosAPI.Services;

public class ColaboracionesService
{
    private readonly IRepository<Colaboracion> _colaboracionRepo;

    public ColaboracionesService(IRepository<Colaboracion> colaboracionRepo)
    {
        _colaboracionRepo = colaboracionRepo;
    }

    /// <summary>
    /// Valida que el usuario pertenezca al proyecto y devuelve su colaboración (con rol cargado).
    /// </summary>
    public async Task<Colaboracion> ValidarPertenencia(int idProyecto, int idUsuario)
    {
        var colaboracion = await _colaboracionRepo.ObtenerUno(
            c => c.IdProyecto == idProyecto && c.IdUsuario == idUsuario,
            includes: [c => c.Rol!]
        );

        if (colaboracion is null)
            throw new RespuestaError("El usuario no pertenece al proyecto.", HttpStatusCode.Forbidden);

        return colaboracion;
    }

    /// <summary>
    /// Valida que el responsable asignado sea colaborador del proyecto.
    /// </summary>
    public async Task ValidarResponsableEsColaborador(int idProyecto, int idResponsable)
    {
        var responsableEsColaborador = await _colaboracionRepo.ObtenerUno(
            c => c.IdProyecto == idProyecto && c.IdUsuario == idResponsable
        );

        if (responsableEsColaborador is null)
            throw new RespuestaError("El responsable asignado debe ser colaborador del proyecto.", HttpStatusCode.BadRequest);
    }
}