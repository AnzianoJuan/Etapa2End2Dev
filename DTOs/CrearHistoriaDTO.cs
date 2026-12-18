using System.ComponentModel.DataAnnotations;
using EtapaDosAPI.Models;

namespace EtapaDosAPI.DTOs;

public class CrearHistoriaDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [MaxLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    public Prioridad Prioridad { get; set; } = Prioridad.MEDIA;

    [Range(1, int.MaxValue, ErrorMessage = "El proyecto es obligatorio.")]
    public int IdProyecto { get; set; }

    public int? IdResponsable { get; set; }

    public List<string> CriteriosAceptacion { get; set; } = new();
}