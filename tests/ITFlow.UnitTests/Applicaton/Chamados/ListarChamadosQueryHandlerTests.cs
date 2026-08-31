using ITFlow.Application.Features.Chamados.Queries.ListarChamados;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;


namespace ITFlow.UnitTests.Applicaton.Chamados;

public class ListarChamadosQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveRetornarListaDeChamados()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();

        var chamados = new List<Chamado>
        {
            new Chamado(
                "Computador sem internet",
                "O computador não consegue acessar a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid()),

            new Chamado(
                "Erro no sistema de faturamento",
                "Ao emitir a nota ocorre uma mensagem de erro.",
                Urgencia.Media,
                Impacto.Medio,
                Guid.NewGuid(),
                Guid.NewGuid())
        };

        chamadoRepositoryMock
            .Setup(repository => repository.ListarAsync())
            .ReturnsAsync(chamados);

        var handler = new ListarChamadosQueryHandler(
            chamadoRepositoryMock.Object);

        var query = new ListarChamadosQuery();

        // Act
        var resultado = await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count);

        chamadoRepositoryMock.Verify(
            repository => repository.ListarAsync(),
            Times.Once);
    }
}
