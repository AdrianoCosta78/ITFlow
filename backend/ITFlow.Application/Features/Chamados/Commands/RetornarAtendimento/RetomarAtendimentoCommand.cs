using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.RetornarAtendimento
{
    public class RetomarAtendimentoCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid TecnicoId { get; set; }
    }
}
