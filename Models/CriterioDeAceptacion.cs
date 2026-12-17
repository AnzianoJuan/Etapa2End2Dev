using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace End2Dev.Etapa2.Models;

public class CriterioDeAceptacion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Descripcion { get; set; } = string.Empty;
    public bool Cumplido { get; set; }

    [ForeignKey(nameof(HistoriaUsuario))]
    public int IdHistoriaUsuario { get; set; }

    public HistoriaDeUsuario? HistoriaUsuario { get; set; }
}