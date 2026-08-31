using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;

namespace ITFlow.UnitTests.Applicaton.Chamados;

public class ObterChamadoPorIdQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_QuandoChamadoExistir_DeveRetornarChamado()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();

        var chamado = new Chamado(
            "Computador sem internet",
            "O computador não consegue acessar a internet.",
            Urgencia.Alta,
            Impacto.Baixo,
            Guid.NewGuid(),
            Guid.NewGuid());

        chamadoRepositoryMock
            .Setup(repository =>
                    repository.ObterPorIdAsync(chamado.Id))
                .ReturnsAsync(chamado);

        var handler = new ObterChamadoPorIdQueryHandler(
            chamadoRepositoryMock.Object);

        var query = new ObterChamadoPorIdQuery
        {
            Id = chamado.Id
        };

        // Act
        var resultado = await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(chamado.Id, resultado.Id);
        Assert.Equal(chamado.Titulo, resultado.Titulo);
    }
    [Fact]
    public async Task HandleAsync_QuandoChamadoNaoExistir_DeveRetornarNull()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();

        var chamadoId = Guid.NewGuid();

        chamadoRepositoryMock
            .Setup(repository =>
                repository.ObterPorIdAsync(chamadoId))
            .ReturnsAsync((Chamado?)null);

        var handler = new ObterChamadoPorIdQueryHandler(
            chamadoRepositoryMock.Object);

        var query = new ObterChamadoPorIdQuery
        {
            Id = chamadoId
        };

        // Act
        var resultado = await handler.HandleAsync(query);

        // Assert
        Assert.Null(resultado);
    }
}

