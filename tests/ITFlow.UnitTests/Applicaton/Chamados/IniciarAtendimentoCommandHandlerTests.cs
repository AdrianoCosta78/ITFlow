using ITFlow.Application.Features.Chamados.Commands.IniciarAtendimento;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class IniciarAtendimentoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveIniciarAtendimentoDoChamado()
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

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamado.Id))
            .ReturnsAsync(chamado);

        var handler =
            new IniciarAtendimentoCommandHandler(
                chamadoRepositoryMock.Object,
                historicoRepositoryMock.Object);

        var command =
            new IniciarAtendimentoCommand
            {
                ChamadoId = chamado.Id,
                TecnicoId = tecnicoId
            };

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal(
            StatusChamado.EmAtendimento,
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
                            TipoAcaoChamado.InicioAtendimento &&
                        historico.UsuarioId == tecnicoId)),
            Times.Once);
    }
}
