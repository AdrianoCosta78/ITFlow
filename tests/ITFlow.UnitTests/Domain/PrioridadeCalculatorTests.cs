using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Enums;
using ITFlow.Domain.Services;

namespace ITFlow.UnitTests.Domain
{
    public class PrioridadeCalculatorTests
    {
        [Theory]
        //Urgência Baixa
        [InlineData(Urgencia.Baixa, Impacto.Baixo, Prioridade.Baixa)]
        [InlineData(Urgencia.Baixa, Impacto.Medio, Prioridade.Baixa)]
        [InlineData(Urgencia.Baixa, Impacto.Alto, Prioridade.Media)]
        [InlineData(Urgencia.Baixa, Impacto.Critico, Prioridade.Alta)]

        //Urgência Média
        [InlineData(Urgencia.Media, Impacto.Baixo, Prioridade.Baixa)]
        [InlineData(Urgencia.Media, Impacto.Medio, Prioridade.Media)]
        [InlineData(Urgencia.Media, Impacto.Alto, Prioridade.Alta)]
        [InlineData(Urgencia.Media, Impacto.Critico, Prioridade.Alta)]

        //Urgência Alta
        [InlineData(Urgencia.Alta, Impacto.Baixo, Prioridade.Media)]
        [InlineData(Urgencia.Alta, Impacto.Medio, Prioridade.Alta)]
        [InlineData(Urgencia.Alta, Impacto.Alto, Prioridade.Critica)]
        [InlineData(Urgencia.Alta, Impacto.Critico, Prioridade.Critica)]

        //Urgência Crítica
        [InlineData(Urgencia.Critica, Impacto.Baixo, Prioridade.Alta)]
        [InlineData(Urgencia.Critica, Impacto.Medio, Prioridade.Alta)]
        [InlineData(Urgencia.Critica, Impacto.Alto, Prioridade.Critica)]
        [InlineData(Urgencia.Critica, Impacto.Critico, Prioridade.Critica)]

        public void Calcular_ComUrgenciaBaixaEImpactoBaixo_DeveRetornarBaixa(
            Urgencia urgencia,
            Impacto impacto,
            Prioridade prioridadeEsperada)
        {
            //Act
            var prioridade = PrioridadeCalculator.Calcular(
                urgencia,
                impacto);
            
            //Assert
            Assert.Equal(prioridadeEsperada, prioridade);
        }
    }
}
