using ITFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Entities;

public class RegraSla
{
    public Guid Id { get; private set; }
    public Prioridade Prioridade { get; private set; }

    public int TempoPrimeiraRespostaMinutos { get; private set; }
    public int TempoResolucaoMinutos { get; private set; }

    public Guid? EquipeId { get; private set; }
    public Equipe? Equipe { get; private set; }

    public bool Ativa { get; private set; }
    public DateTime DataCadastro { get; private set; }

    private RegraSla()
    {
    }

    public RegraSla(
        Prioridade prioridade,
        int tempoPrimeiraRespostaMinutos,
        int tempoResolucaoMinutos,
        Guid? equipeId = null)
    {
        if (!Enum.IsDefined(typeof(Prioridade), prioridade))
        {
            throw new ArgumentOutOfRangeException(
                nameof(prioridade),
                "A prioridade informada é inválida.");
        }

        if (tempoPrimeiraRespostaMinutos <= 0)
        {
            throw new ArgumentException(
                "O tempo de primeira resposta deve ser maior que zero.");
        }

        if (tempoResolucaoMinutos <= 0)
        {
            throw new ArgumentException(
                "O tempo de resolução deve ser maior que zero.");
        }

        if (tempoResolucaoMinutos < tempoPrimeiraRespostaMinutos)
        {
            throw new ArgumentException(
                "O tempo de resolução não pode ser menor que o tempo de primeira resposta.");
        }

        Id = Guid.NewGuid();

        Prioridade = prioridade;
        TempoPrimeiraRespostaMinutos = tempoPrimeiraRespostaMinutos;
        TempoResolucaoMinutos = tempoResolucaoMinutos;

        EquipeId = equipeId;

        Ativa = true;
        DataCadastro = DateTime.UtcNow;
    }
}
