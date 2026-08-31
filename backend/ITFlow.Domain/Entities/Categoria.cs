using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Entities;

public class Categoria
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public bool Ativa { get; private set; }
    public Guid? EquipeId { get; private set; }
    public Equipe? Equipe { get; private set; }
    public DateTime DataCadastro { get; private set; }

    private Categoria()
    {
        Nome = string.Empty;
        Descricao = string.Empty;
    }

    public Categoria(
        string nome,
        string descricao,
        Guid? equipeId = null)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
        EquipeId = equipeId;
        Ativa = true;
        DataCadastro = DateTime.UtcNow;
    }
}
