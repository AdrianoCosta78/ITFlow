using ITFlow.Application.Features.Chamados.Commands.ResolverChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class ResolverChamadoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveResolverChamado()
    {
        // Arrange
        var chamadoRepositoryMock =
            new Mock<IChamadoRepository>();

        var historicoRepositoryMock =
            new Mock<IHistoricoChamadoRepository>();

        var chamado = new Chamado(
            "Computador sem internet",
            "O computador não consegue acessar a internet.",
            Urgencia.Alta,
            Impacto.Baixo,
            Guid.NewGuid(),
            Guid.NewGuid());

        var tecnicoId = Guid.NewGuid();

        chamado.Assumir(tecnicoId);
        chamado.IniciarAtendimento();

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamado.Id))
            .ReturnsAsync(chamado);

        var handler = new ResolverChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new ResolverChamadoCommand
        {
            ChamadoId = chamado.Id,
            TecnicoId = tecnicoId,
            Solucao = "Configuração de rede corrigida."
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal(
            StatusChamado.Resolvido,
            chamado.Status);

        Assert.Equal(
            "Configuração de rede corrigida.",
            chamado.Solucao);

        chamadoRepositoryMock.Verify(
            repository =>
                repository.AtualizarAsync(chamado),
            Times.Once);

        historicoRepositoryMock.Verify(
            repository =>
                repository.AdicionarAsync(
                    It.Is<HistoricoChamado>(historico =>
                        historico.ChamadoId == chamado.Id &&
                        historico.Acao ==
                            TipoAcaoChamado.Resolucao &&
                        historico.UsuarioId == tecnicoId)),
            Times.Once);
    }
}
