using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Application.Features.Chamados.Commands.AguardarUsuario
{
    public class AguardarUsuarioCommand
    {
        public Guid ChamadoId { get; set; }
        public Guid TecnicoId { get; set; }
    }
}
