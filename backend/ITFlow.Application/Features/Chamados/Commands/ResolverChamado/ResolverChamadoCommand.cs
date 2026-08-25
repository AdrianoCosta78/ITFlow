using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.ResolverChamado
{
    public class ResolverChamadoCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid TecnicoId { get; set; }
        public string Solucao { get; set; } = string.Empty;
    }
}
