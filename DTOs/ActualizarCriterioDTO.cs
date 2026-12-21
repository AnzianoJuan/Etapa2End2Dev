namespace EtapaDosAPI.DTOs
{
    public class ActualizarCriterioDTO
    {
        public int? Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool? Cumplido { get; set; }
        public bool Eliminar { get; set; } = false;
    }
}