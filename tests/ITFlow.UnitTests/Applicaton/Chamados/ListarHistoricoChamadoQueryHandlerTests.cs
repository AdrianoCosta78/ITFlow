using ITFlow.Application.Features.Chamados.Queries.ListarHistoricoChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Application.Chamados;

public class ListarHistoricoChamadoQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveRetornarHistoricoDoChamado()
    {
        // Arrange
        var historicoRepositoryMock =
            new Mock<IHistoricoChamadoRepository>();

        var chamadoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var historicos = new List<HistoricoChamado>
        {
            new HistoricoChamado(
                chamadoId,
                TipoAcaoChamado.Criacao,
                "Chamado criado.",
                usuarioId),

            new HistoricoChamado(
                chamadoId,
                TipoAcaoChamado.Assumido,
                "Chamado assumido pelo técnico.",
                usuarioId)
        };

        historicoRepositoryMock
            .Setup(repository =>
                repository.ListarPorChamadoIdAsync(chamadoId))
            .ReturnsAsync(historicos);

        var handler =
            new ListarHistoricoChamadoQueryHandler(
                historicoRepositoryMock.Object);

        var query =
            new ListarHistoricoChamadoQuery
            {
                ChamadoId = chamadoId
            };

        // Act
        var resultado =
            await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count);

        historicoRepositoryMock.Verify(
            repository =>
                repository.ListarPorChamadoIdAsync(chamadoId),
            Times.Once);
    }
}
