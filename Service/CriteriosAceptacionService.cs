using System.Net;
using End2Dev.Etapa2.Models;
using EtapaDosAPI.Models;
using EtapaDosAPI.Repositories;
using EtapaDosAPI.Utils.Respuestas;

namespace EtapaDosAPI.Services;

public class CriteriosAceptacionService
{
    private readonly IRepository<CriterioDeAceptacion> _criterioRepo;

    public CriteriosAceptacionService(IRepository<CriterioDeAceptacion> criterioRepo)
    {
        _criterioRepo = criterioRepo;
    }

    public async Task<CriterioDeAceptacion> CrearCriterio(int idHistoria, string descripcion)
    {
        var criterio = new CriterioDeAceptacion
        {
            IdHistoriaUsuario = idHistoria,
            Descripcion = descripcion.Trim(),
            Cumplido = false
        };

        return await _criterioRepo.CrearUno(criterio);
    }

    public async Task<CriterioDeAceptacion> ActualizarCriterio(
        int idHistoria,
        int idCriterio,
        string descripcion,
        bool? cumplido = null)
    {
        var criterio = await ObtenerCriterioDeHistoria(idHistoria, idCriterio);
        criterio.Descripcion = descripcion.Trim();

        if (cumplido.HasValue)
            criterio.Cumplido = cumplido.Value;

        return await _criterioRepo.ActualizarUno(criterio);
    }

    public async Task EliminarCriterio(int idHistoria, int idCriterio)
    {
        var criterio = await ObtenerCriterioDeHistoria(idHistoria, idCriterio);
        await _criterioRepo.EliminarUno(criterio);
    }

    private async Task<CriterioDeAceptacion> ObtenerCriterioDeHistoria(int idHistoria, int idCriterio)
    {
        var criterio = await _criterioRepo.ObtenerUno(
            c => c.Id == idCriterio && c.IdHistoriaUsuario == idHistoria
        );

        if (criterio is null)
            throw new RespuestaError(
                $"El criterio con id {idCriterio} no existe en la historia.",
                HttpStatusCode.NotFound
            );

        return criterio;
    }
}