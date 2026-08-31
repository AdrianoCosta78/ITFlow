using ITFlow.Application.Features.Chamados.Commands.CancelarChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class CancelarChamadoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveCancelarChamado()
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

        var usuarioId = Guid.NewGuid();

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamado.Id))
            .ReturnsAsync(chamado);

        var handler = new CancelarChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new CancelarChamadoCommand
        {
            ChamadoId = chamado.Id,
            UsuarioId = usuarioId,
            Motivo = "O problema foi resolvido antes do atendimento."
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal(
            StatusChamado.Cancelado,
            chamado.Status);

        Assert.Equal(
            command.Motivo,
            chamado.MotivoCancelamento);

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
                            TipoAcaoChamado.Cancelamento &&
                        historico.UsuarioId == usuarioId)),
            Times.Once);
    }
}
