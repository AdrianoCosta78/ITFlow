using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace ITFlow.UnitTests.Application.Chamados;

public class AbrirChamadoCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeveAdicionarChamadoNoRepositorio()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();
        var historicoRepositoryMock = new Mock<IHistoricoChamadoRepository>();

        var handler = new AbrirChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new AbrirChamadoCommand
        {
            Titulo = "Computador sem internet",
            Descricao = "O computador não consegue acessar a internet.",
            Urgencia = Urgencia.Alta,
            Impacto = Impacto.Baixo,
            SolicitanteId = Guid.NewGuid(),
            CategoriaId = Guid.NewGuid()
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        chamadoRepositoryMock.Verify(
            repository => repository.AdicionarAsync(
                It.IsAny<Chamado>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_DeveAdicionarChamadoComDadosDoCommand()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();
        var historicoRepositoryMock = new Mock<IHistoricoChamadoRepository>();

        var handler = new AbrirChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new AbrirChamadoCommand
        {
            Titulo = "Computador sem internet",
            Descricao = "O computador não consegue acessar a internet.",
            Urgencia = Urgencia.Alta,
            Impacto = Impacto.Baixo,
            SolicitanteId = Guid.NewGuid(),
            CategoriaId = Guid.NewGuid()
        };

        // Act
        await handler.HandleAsync(command);

        // Assert
        chamadoRepositoryMock.Verify(
            repository => repository.AdicionarAsync(
                It.Is<Chamado>(chamado =>
                    chamado.Titulo == command.Titulo &&
                    chamado.Descricao == command.Descricao &&
                    chamado.Urgencia == command.Urgencia &&
                    chamado.Impacto == command.Impacto)),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_DeveAdicionarHistoricoDeCriacao()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();
        var historicoRepositoryMock = new Mock<IHistoricoChamadoRepository>();

        var handler = new AbrirChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var solicitanteId = Guid.NewGuid();

        var command = new AbrirChamadoCommand
        {
            Titulo = "Computador sem internet",
            Descricao = "O computador não consegue acessar a internet.",
            Urgencia = Urgencia.Alta,
            Impacto = Impacto.Baixo,
            SolicitanteId = solicitanteId,
            CategoriaId = Guid.NewGuid()
        };

        // Act
        var chamado = await handler.HandleAsync(command);

        // Assert
        historicoRepositoryMock.Verify(
            repository => repository.AdicionarAsync(
                It.Is<HistoricoChamado>(historico =>
                    historico.ChamadoId == chamado.Id &&
                    historico.Acao == TipoAcaoChamado.Criacao &&
                    historico.Descricao == "Chamado criado." &&
                    historico.UsuarioId == solicitanteId)),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_DeveRetornarChamadoCriado()
    {
        // Arrange
        var chamadoRepositoryMock = new Mock<IChamadoRepository>();
        var historicoRepositoryMock = new Mock<IHistoricoChamadoRepository>();

        var handler = new AbrirChamadoCommandHandler(
            chamadoRepositoryMock.Object,
            historicoRepositoryMock.Object);

        var command = new AbrirChamadoCommand
        {
            Titulo = "Computador sem internet",
            Descricao = "O computador não consegue acessar a internet.",
            Urgencia = Urgencia.Alta,
            Impacto = Impacto.Baixo,
            SolicitanteId = Guid.NewGuid(),
            CategoriaId = Guid.NewGuid()
        };

        // Act
        var chamado = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(chamado);

        Assert.Equal(
            command.Titulo,
            chamado.Titulo);

        Assert.Equal(
            command.Descricao,
            chamado.Descricao);

        Assert.Equal(
            StatusChamado.Aberto,
            chamado.Status);
    }
}

