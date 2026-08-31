using ITFlow.Application.Features.Chamados.Commands.RetomarAtendimento;
using ITFlow.Application.Features.Chamados.Commands.RetornarAtendimento;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class RetomarAtendimentoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveRetomarAtendimentoDoChamado()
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
        chamado.AguardarUsuario();

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamado.Id))
            .ReturnsAsync(chamado);

        var handler = new RetomarAtendimentoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new RetomarAtendimentoCommand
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
                            TipoAcaoChamado.RetomadaAtendimento &&
                        historico.UsuarioId == tecnicoId)),
            Times.Once);
    }
}
