using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Enums;

public enum StatusChamado
{
    Aberto = 1,
    EmAnalise = 2,
    EmAtendimento = 3,
    AguardandoUsuario = 4,
    Resolvido = 5,
    Fechado = 6,
    Cancelado = 7
}
