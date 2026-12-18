using System.Net;
using End2Dev.Etapa2.Models;
using EtapaDosAPI.Repositories;
using EtapaDosAPI.Utils.Respuestas;

namespace EtapaDosAPI.Services;

public class ProyectosService
{
    private readonly IRepository<Proyecto> _proyectoRepo;

    public ProyectosService(IRepository<Proyecto> proyectoRepo)
    {
        _proyectoRepo = proyectoRepo;
    }

    /// <summary>
    /// Verifica que el proyecto exista para operaciones de historias de usuario (RF-05).
    /// </summary>
    public async Task<Proyecto> ObtenerProyectoPorId(int idProyecto)
    {
        var proyecto = await _proyectoRepo.ObtenerUno(p => p.Id == idProyecto);

        if (proyecto is null)
            throw new RespuestaError("El proyecto especificado no existe.", HttpStatusCode.NotFound);

        return proyecto;
    }
}