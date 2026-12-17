using EtapaDosAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace End2Dev.Etapa2.Models;

public class HistoriaDeUsuario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public Prioridad Prioridad { get; set; } = Prioridad.MEDIA;
    public EstadoHistoria Estado { get; set; } = EstadoHistoria.BACKLOG;

    [ForeignKey(nameof(Proyecto))]
    public int IdProyecto { get; set; }

    [ForeignKey(nameof(Responsable))]
    public int? IdResponsable { get; set; }

    public Proyecto? Proyecto { get; set; }
    public Usuario? Responsable { get; set; }
    public List<CriterioDeAceptacion> CriteriosAceptacion { get; set; } = new();

    public bool Archivada { get; set; }
    public DateTime? FechaCierre { get; set; }
    public DateTime FechaUltimaActualizacion { get; set; } = DateTime.UtcNow;
}