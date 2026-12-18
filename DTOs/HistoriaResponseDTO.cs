using EtapaDosAPI.Models;

namespace EtapaDosAPI.DTOs
{
    public class HistoriaResponseDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public Prioridad Prioridad { get; set; }
        public EstadoHistoria Estado { get; set; }
        public int IdProyecto { get; set; }
        public int? IdResponsable { get; set; }
        public bool Archivada { get; set; }
        public DateTime? FechaCierre { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public List<CriterioResponseDto> CriteriosAceptacion { get; set; } = new();
    }
}
