using EtapaDosAPI.Models;

namespace EtapaDosAPI.DTOs;

public class HistoriaResumenDTO
{
    public int NumeroEnProyecto { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public Prioridad Prioridad { get; set; }
    public EstadoHistoria Estado { get; set; }
    public int? IdResponsable { get; set; }
}