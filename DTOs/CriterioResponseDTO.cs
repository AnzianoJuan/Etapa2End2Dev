namespace EtapaDosAPI.DTOs;

public class CriterioResponseDto
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool Cumplido { get; set; }
}