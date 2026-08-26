namespace ITFlow.Web.Models
{
    public class CancelarChamadoViewModel
    {
        public Guid ChamadoId { get; set; }

        public Guid UsuarioId { get; set; }

        public string Motivo { get; set; } = string.Empty;
    }
}
