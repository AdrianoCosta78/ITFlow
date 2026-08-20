using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Enums
{
    public enum TipoAcaoChamado
    {
        Criacao = 1,
        Assumido = 2,
        InicioAtendimento = 3,
        AguardandoUsuario = 4,
        RetomadaAtendimento = 5,
        Resolucao = 6,
        Fechamento = 7,
        RetornoAtendimento = 8,
        Cancelamento = 9
    }
}
