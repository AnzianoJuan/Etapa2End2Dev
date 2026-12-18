using EtapaDosAPI.Models;

namespace EtapaDosAPI.DTOs
{
    public class ActualizarHistoriaDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public Prioridad Prioridad { get; set; }
        public int? IdResponsable { get; set; }

        public List<ActualizarCriterioDTO> CriteriosAceptacion { get; set; } = [];
    }
}
