using System.Net;
using EtapaDosAPI.DTOs;
using EtapaDosAPI.Services;
using EtapaDosAPI.Utils.Respuestas;
using Microsoft.AspNetCore.Mvc;

namespace EtapaDosAPI.Controllers
{
    /// <summary>
    /// Controlador encargado de gestionar las historias de usuario (RF-05).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(Respuesta), StatusCodes.Status500InternalServerError)]
    public class HistoriasDeUsuarioController : ControllerBase
    {
        private readonly HistoriaDeUsuarioService _service;

        /// <summary>
        /// Inyecta el servicio de historias de usuario.
        /// </summary>
        public HistoriasDeUsuarioController(HistoriaDeUsuarioService service)
        {
            _service = service;
        }

        /// <summary>
        /// Crea una nueva historia de usuario dentro de un proyecto.
        /// </summary>
        /// <param name="crearDto">Datos de entrada para crear la historia.</param>
        /// <returns>Respuesta estandarizada con la historia creada.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Respuesta>> CrearHistoria([FromBody] CrearHistoriaDto crearDto)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();

                var historiaCreada = await _service.CrearHistoriaDeUsuarioAsync(crearDto, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Historia de usuario creada correctamente!",
                    HttpStatusCode.Created,
                    historiaCreada
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode(
                    (int)error.CodigoEstado,
                    error.Res
                );
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Obtiene el listado resumido de historias de usuario de un proyecto.
        /// </summary>
        /// <param name="idProyecto">ID del proyecto en la base de datos.</param>
        /// <returns>Lista resumida sin exponer el ID real de cada historia.</returns>
        [HttpGet("proyecto/{idProyecto:int}")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Respuesta>> ObtenerHistoriasDeUsuarioPorProyecto([FromRoute] int idProyecto)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();

                var historias = await _service.ObtenerHistoriasDeUsuarioPorProyecto(idProyecto, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Historias de usuario obtenidas correctamente.",
                    HttpStatusCode.OK,
                    historias
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode(
                    (int)error.CodigoEstado,
                    error.Res
                );
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }


        /// <summary>
        /// Obtiene el detalle completo de una historia de usuario por su ID.
        /// </summary>
        /// <param name="idHistoria">ID de la historia de usuario.</param>
        /// <returns>Detalle de la historia incluyendo criterios de aceptación.</returns>
        [HttpGet("{idHistoria:int}")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Respuesta>> ObtenerDetalleHistoriaDeUsuarioPorId([FromRoute] int idHistoria)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();

                var historia = await _service.ObtenerDetalleHistoriaDeUsuarioPorId(idHistoria, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Detalle de la historia de usuario obtenido correctamente.",
                    HttpStatusCode.OK,
                    historia
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode(
                    (int)error.CodigoEstado,
                    error.Res
                );
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Actualiza los datos base y los criterios de aceptación de una historia de usuario (RF-05).
        /// </summary>
        [HttpPut("{idHistoria:int}")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Respuesta>> ActualizarHistoriaDeUsuario(
            [FromRoute] int idHistoria,
            [FromBody] ActualizarHistoriaDTO dto)
        {
            try
            {
                // Obtenemos el Id del usuario autenticado desde el contexto/token (mismo helper que usás en el resto del controller).
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();

                // Delegamos toda la validación y los cambios (historia + criterios) al service.
                var historiaActualizada = await _service.ActualizarHistoriaDeUsuario(
                    idHistoria,
                    dto,
                    idUsuarioSolicitante
                );

                RespuestaExito exito = new RespuestaExito(
                    "Historia de usuario actualizada correctamente.",
                    HttpStatusCode.OK,
                    historiaActualizada
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                // Errores de negocio controlados (400, 403, 404, etc.).
                return StatusCode((int)error.CodigoEstado, error.Res);
            }
            catch (Exception error)
            {
                // Fallo inesperado del servidor.
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Mueve una historia de usuario entre estados del backlog y el tablero Kanban (CU-07 / RF-05.4).
        /// </summary>
        [HttpPatch("{idHistoria:int}/estado")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Respuesta>> MoverHistoria(
            [FromRoute] int idHistoria,
            [FromBody] MoverHistoriaDTO dto)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();
                var historiaMovida = await _service.MoverHistoriaDeUsuario(idHistoria, dto, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Estado de la historia actualizado correctamente.",
                    HttpStatusCode.OK,
                    historiaMovida
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode((int)error.CodigoEstado, error.Res);
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Archiva una historia de usuario si está en HECHO (CU-08 / RF-05.5).
        /// </summary>
        [HttpPatch("{idHistoria:int}/archivar")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Respuesta>> ArchivarHistoria([FromRoute] int idHistoria)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();
                var historiaArchivada = await _service.ArchivarHistoriaDeUsuario(idHistoria, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Historia de usuario archivada correctamente.",
                    HttpStatusCode.OK,
                    historiaArchivada
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode((int)error.CodigoEstado, error.Res);
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Obtiene el historial de historias archivadas de un proyecto en modo solo lectura (CU-09 / RF-05.6).
        /// </summary>
        [HttpGet("proyecto/{idProyecto:int}/archivadas")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Respuesta>> ObtenerHistoriasArchivadasPorProyecto([FromRoute] int idProyecto)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();
                var historias = await _service.ObtenerHistoriasArchivadasPorProyecto(idProyecto, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Historial de historias archivadas obtenido correctamente.",
                    HttpStatusCode.OK,
                    historias
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode((int)error.CodigoEstado, error.Res);
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }

        /// <summary>
        /// Elimina de forma definitiva una historia de usuario (CU-10 / RF-05.7 / RN-07).
        /// </summary>
        [HttpDelete("{idHistoria:int}")]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(Respuesta), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Respuesta>> EliminarHistoria([FromRoute] int idHistoria)
        {
            try
            {
                var idUsuarioSolicitante = ObtenerIdUsuarioActual();
                await _service.EliminarHistoriaDeUsuario(idHistoria, idUsuarioSolicitante);

                RespuestaExito exito = new RespuestaExito(
                    "Historia de usuario eliminada correctamente.",
                    HttpStatusCode.OK,
                    null
                );

                return StatusCode((int)exito.CodigoEstado, exito.Res);
            }
            catch (RespuestaError error)
            {
                return StatusCode((int)error.CodigoEstado, error.Res);
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Respuesta(error.Message)
                );
            }
        }


        /// <summary>
        /// Devuelve temporalmente el ID de un usuario de prueba mientras no se integra JWT.
        /// Usá 2 para probar como Usuario Admin o 3 para probar como Usuario Miembro.
        /// </summary>
        private int ObtenerIdUsuarioActual()
        {
            return 2;
        }
    }
}