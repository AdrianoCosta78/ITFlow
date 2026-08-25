using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.AssumirChamado
{
    public class AssumirChamadoCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid TecnicoId { get; set; }
    }
}
