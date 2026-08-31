using ITFlow.Application.Features.Chamados.Commands.AguardarUsuario;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class AguardarUsuarioCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveAlterarStatusParaAguardandoUsuario()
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

        var handler = new AguardarUsuarioCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new AguardarUsuarioCommand
        {
            ChamadoId = chamado.Id,
            TecnicoId = tecnicoId
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal(
            StatusChamado.AguardandoUsuario,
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
                            TipoAcaoChamado.AguardandoUsuario &&
                        historico.UsuarioId == tecnicoId)),
            Times.Once);
    }
}
