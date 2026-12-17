using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace End2Dev.Etapa2.Models;

public class Colaboracion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey(nameof(Usuario))]
    public int IdUsuario { get; set; }

    [ForeignKey(nameof(Proyecto))]
    public int IdProyecto { get; set; }

    [ForeignKey(nameof(Rol))]
    public int IdRol { get; set; }

    public Usuario? Usuario { get; set; }
    public Proyecto? Proyecto { get; set; }
    public Rol? Rol { get; set; }

    public bool EsAdministrador() =>
        string.Equals(Rol?.Nombre, "Administrador", StringComparison.OrdinalIgnoreCase);
}