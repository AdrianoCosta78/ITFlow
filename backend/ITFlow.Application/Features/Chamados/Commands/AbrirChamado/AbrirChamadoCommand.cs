using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.AbrirChamado;

public class AbrirChamadoCommand
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;

    public Urgencia Urgencia { get; set; }
    public Impacto Impacto { get; set; }

    public Guid SolicitanteId { get; set; }
}
