using ITFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string SenhaHash { get; private set; }
    public PerfilUsuario Perfil { get; private set; }
    public bool Ativo { get; private set; }
    public Guid? EquipeId { get; private set; }
    public Equipe? Equipe { get; private set; }
    public DateTime DataCadastro { get; private set; }
    public DateTime? UltimoAcesso { get; private set; }

    private Usuario()
    {
        Nome = string.Empty;
        Email = string.Empty;
        SenhaHash = string.Empty;
    }

    public Usuario(
        string nome,
        string email,
        string senhaHash,
        PerfilUsuario perfil,
        Guid? equipeId = null)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        Perfil = perfil;
        EquipeId = equipeId;
        Ativo = true;
        DataCadastro = DateTime.UtcNow;
    }
}
