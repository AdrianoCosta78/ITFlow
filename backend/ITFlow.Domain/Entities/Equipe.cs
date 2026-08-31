using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Entities;

public class Equipe
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public bool Ativa { get; private set; }
    public Guid? ResponsavelId { get; private set; }
    public Usuario? Responsavel { get; private set; }
    public DateTime DataCadastro { get; private set; }

    private Equipe()
    {
        Nome = string.Empty;
        Descricao = string.Empty;
    }

    public Equipe(
        string nome,
        string descricao,
        Guid? responsavelId = null)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
        ResponsavelId = responsavelId;
        Ativa = true;
        DataCadastro = DateTime.UtcNow;
    }
}
