using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.AguardarUsuario;

public class AguardarUsuarioCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public AguardarUsuarioCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task HandleAsync(AguardarUsuarioCommand command)
    {
        var chamado =
            await _chamadoRepository.ObterPorIdAsync(command.ChamadoId);

        if (chamado is null)
        {
            throw new InvalidOperationException(
                "Chamado não encontrado.");
        }

        chamado.AguardarUsuario();

        await _chamadoRepository.AtualizarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.AguardandoUsuario,
            "Chamado aguardando resposta do usuário.",
            command.TecnicoId);

        await _historicoRepository.AdicionarAsync(historico);
    }
}
