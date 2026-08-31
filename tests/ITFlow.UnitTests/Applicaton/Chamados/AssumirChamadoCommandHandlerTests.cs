using ITFlow.Application.Features.Chamados.Commands.AssumirChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITFlow.UnitTests.Applicaton.Chamados
{
    public class AssumirChamadoCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_DeveAssumirChamado()
        {
            // Arrange
            var chamadoRepositoryMock = new Mock<IChamadoRepository>();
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

            chamadoRepositoryMock
                .Setup(repository =>
                    repository.ObterPorIdAsync(chamado.Id))
                .ReturnsAsync(chamado);

            var handler = new AssumirChamadoCommandHandler(
                chamadoRepositoryMock.Object,
                historicoRepositoryMock.Object);

            var command = new AssumirChamadoCommand
            {
                ChamadoId = chamado.Id,
                TecnicoId = tecnicoId
            };

            // Act
            await handler.HandleAsync(command);

            // Assert
            Assert.Equal(
                StatusChamado.EmAnalise,
                chamado.Status);

            Assert.Equal(
                tecnicoId,
                chamado.TecnicoResponsavelId);

            chamadoRepositoryMock.Verify(
                repository => repository.AtualizarAsync(chamado),
                Times.Once);

            historicoRepositoryMock.Verify(
                repository => repository.AdicionarAsync(
                    It.IsAny<HistoricoChamado>()),
                Times.Once);
        }
    }
}
