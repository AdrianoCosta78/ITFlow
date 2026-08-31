using ITFlow.Application.Features.Chamados.Commands.FecharChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class FecharChamadoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveFecharChamado()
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
        var usuarioId = Guid.NewGuid();

        chamado.Assumir(tecnicoId);
        chamado.IniciarAtendimento();
        chamado.Resolver("Configuração de rede corrigida.");

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamado.Id))
            .ReturnsAsync(chamado);

        var handler = new FecharChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new FecharChamadoCommand
        {
            ChamadoId = chamado.Id,
            UsuarioId = usuarioId
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal(
            StatusChamado.Fechado,
            chamado.Status);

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
                            TipoAcaoChamado.Fechamento &&
                        historico.UsuarioId == usuarioId)),
            Times.Once);
    }
}
