namespace ITFlow.Web.Models.Chamados;

public class HistoricoChamadoViewModel
{
    public Guid Id { get; set; }
    public Guid ChamadoId { get; set; }
    public int Acao { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public Guid UsuarioId { get; set; }
    public DateTime DataHora { get; set; }
}
