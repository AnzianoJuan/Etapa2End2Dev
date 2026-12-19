using EtapaDosAPI.Models;

public class HistoriaResumenDTO
{
    public int Id { get; set; }
    public int NumeroEnProyecto { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public Prioridad Prioridad { get; set; }
    public EstadoHistoria Estado { get; set; }
    public int? IdResponsable { get; set; }
    public bool Archivada { get; set; }
}