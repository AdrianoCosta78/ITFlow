namespace ITFlow.Web.Models.Chamados;

public class ChamadoDetalhesViewModel
{
    public ChamadoViewModel Chamado { get; set; } = new();

    public List<HistoricoChamadoViewModel> Historico { get; set; } = new();
}
