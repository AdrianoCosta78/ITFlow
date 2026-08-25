using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.IniciarAtendimento
{
    public class IniciarAtendimentoCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid TecnicoId { get; set; }
    }
}
