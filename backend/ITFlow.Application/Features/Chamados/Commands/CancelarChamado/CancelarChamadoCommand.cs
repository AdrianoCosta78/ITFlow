using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.CancelarChamado
{
    public class CancelarChamadoCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid UsuarioId { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}
