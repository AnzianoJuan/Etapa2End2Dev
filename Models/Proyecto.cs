using EtapaDosAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace End2Dev.Etapa2.Models;

public class Proyecto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    public List<HistoriaDeUsuario> Historias { get; set; } = new();
    public List<Colaboracion> Colaboraciones { get; set; } = new();
}