using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.FecharChamado;

public class FecharChamadoCommand
{
    public Guid ChamadoId { get; set; }
    public Guid UsuarioId { get; set; }
}
