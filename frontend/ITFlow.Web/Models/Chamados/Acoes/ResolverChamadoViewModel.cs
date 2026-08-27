namespace ITFlow.Web.Models.Chamados.Acoes
{
    public class ResolverChamadoViewModel
    {
        public Guid ChamadoId { get; set; }

        public Guid TecnicoId { get; set; }

        public string Solucao { get; set; } = string.Empty;
    }
}
