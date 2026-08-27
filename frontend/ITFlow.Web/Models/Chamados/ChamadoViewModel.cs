namespace ITFlow.Web.Models.Chamados;

public class ChamadoViewModel
{
    public Guid Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int Urgencia { get; set; }

    public int Impacto { get; set; }

    public int Prioridade { get; set; }

    public int Status { get; set; }

    public Guid? TecnicoResponsavelId { get; set; }

    public string? Solucao { get; set; }

    public string? MotivoCancelamento { get; set; }

    public string UrgenciaDescricao => Urgencia switch
    {
        1 => "Baixa",
        2 => "Média",
        3 => "Alta",
        _ => "Não definida"
    };

    public string ImpactoDescricao => Impacto switch
    {
        1 => "Baixo",
        2 => "Médio",
        3 => "Alto",
        _ => "Não definido"
    };

    public string PrioridadeDescricao => Prioridade switch
    {
        1 => "Baixa",
        2 => "Média",
        3 => "Alta",
        _ => "Não definida"
    };

    public string StatusDescricao => Status switch
    {
        1 => "Aberto",
        2 => "Em análise",
        3 => "Em atendimento",
        4 => "Aguardando usuário",
        5 => "Resolvido",
        6 => "Fechado",
        7 => "Cancelado",
        _ => "Desconhecido"
    };

    public string PrioridadeClasse => Prioridade switch
    {
        1 => "bg-success",
        2 => "bg-warning text-dark",
        3 => "bg-danger",
        _ => "bg-secondary"
    };

    public string StatusClasse => Status switch
    {
        1 => "bg-primary",
        2 => "bg-warning text-dark",
        3 => "bg-info text-dark",
        4 => "bg-secondary",
        5 => "bg-success",
        6 => "bg-dark",
        7 => "bg-danger",
        _ => "bg-secondary"
    };

    public string UrgenciaClasse => Urgencia switch
    {
        1 => "bg-success",
        2 => "bg-warning text-dark",
        3 => "bg-danger",
        _ => "bg-secondary"
    };

    public string ImpactoClasse => Impacto switch
    {
        1 => "bg-success",
        2 => "bg-warning text-dark",
        3 => "bg-danger",
        _ => "bg-secondary"
    };
}
