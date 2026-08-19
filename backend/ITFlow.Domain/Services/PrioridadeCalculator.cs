using ITFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Services;

public static class PrioridadeCalculator
{
    public static Prioridade Calcular(Urgencia urgencia, Impacto impacto)
    {
        return (urgencia, impacto) switch
        {
            //Urgência Baixa
            (Urgencia.Baixa, Impacto.Baixo) => Prioridade.Baixa,
            (Urgencia.Baixa, Impacto.Medio) => Prioridade.Baixa,
            (Urgencia.Baixa, Impacto.Alto) => Prioridade.Media,
            (Urgencia.Baixa, Impacto.Critico) => Prioridade.Alta,

            //Urgência Média
            (Urgencia.Media, Impacto.Baixo) => Prioridade.Baixa,
            (Urgencia.Media, Impacto.Medio) => Prioridade.Media,
            (Urgencia.Media, Impacto.Alto) => Prioridade.Alta,
            (Urgencia.Media, Impacto.Critico) => Prioridade.Alta,

            //Urgência Alta
            (Urgencia.Alta, Impacto.Baixo) => Prioridade.Media,
            (Urgencia.Alta, Impacto.Medio) => Prioridade.Alta,
            (Urgencia.Alta, Impacto.Alto) => Prioridade.Critica,
            (Urgencia.Alta, Impacto.Critico) => Prioridade.Critica,

            //Urgência Crítica
            (Urgencia.Critica, Impacto.Baixo) => Prioridade.Alta,
            (Urgencia.Critica, Impacto.Medio) => Prioridade.Alta,
            (Urgencia.Critica, Impacto.Alto) => Prioridade.Critica,
            (Urgencia.Critica, Impacto.Critico) => Prioridade.Critica,

            _ => throw new NotImplementedException(
                $"Combinação inválida: Urgência {urgencia} / Impacto {impacto}")
        };

    }
}
