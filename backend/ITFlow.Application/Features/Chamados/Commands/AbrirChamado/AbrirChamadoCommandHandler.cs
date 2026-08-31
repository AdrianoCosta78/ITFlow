using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.AbrirChamado;

public class AbrirChamadoCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public AbrirChamadoCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task<Chamado> HandleAsync(
        AbrirChamadoCommand command)
    {
        var chamado = new Chamado(
            command.Titulo,
            command.Descricao,
            command.Urgencia,
            command.Impacto,
            command.SolicitanteId,
            command.CategoriaId);

        await _chamadoRepository.AdicionarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.Criacao,
            "Chamado criado.",
            command.SolicitanteId);

        await _historicoRepository.AdicionarAsync(historico);

        return chamado;
    }
}
