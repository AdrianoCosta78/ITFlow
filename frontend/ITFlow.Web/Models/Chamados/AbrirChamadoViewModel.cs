using System.ComponentModel.DataAnnotations;

namespace ITFlow.Web.Models.Chamados;

public class AbrirChamadoViewModel
{
    public Guid SolicitanteId { get; set; }

    [Required(ErrorMessage = "Informe o título do chamado")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição do problema")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a urgência")]
    [Display(Name = "Urgência")]
    public int Urgencia { get; set; }

    [Required(ErrorMessage = "Informe o impacto")]
    [Display(Name = "Impacto")]
    public int Impacto { get; set; }    

}
