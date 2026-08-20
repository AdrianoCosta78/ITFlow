using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.UnitTests.Domain
{
    public class HistoricoChamadoTests
    {
        [Fact]
        public void CriarHistorico_DeveArmazenarAcaoEDescricao()
        {
            // Arrange
            var chamadoId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            // Act
            var historico = new HistoricoChamado(
                chamadoId,
                TipoAcaoChamado.Criacao,
                "Chamado criado.",
                usuarioId);

            // Assert
            Assert.Equal(
                TipoAcaoChamado.Criacao,
                historico.Acao);

            Assert.Equal(
                "Chamado criado.",
                historico.Descricao);
        }
        [Fact]
        public void CriarHistorico_ComChamadoIdVazio_DeveLancarExcecao()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new HistoricoChamado(
                    Guid.Empty,
                    TipoAcaoChamado.Criacao,
                    "Chamado criado.",
                    usuarioId));
            Assert.Equal(
                "O chamado é obrigatório.",
                exception.Message);
        }

        [Fact]
        public void CriarHistorico_ComUsuarioIdVazio_DeveLancarExcecao()
        {
            // Arrange
            var chamadoId = Guid.NewGuid();
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new HistoricoChamado(
                    chamadoId,
                    TipoAcaoChamado.Criacao,
                    "Chamado criado.",
                    Guid.Empty));
            Assert.Equal(
                "O usuário responsável é obrigatório.",
                exception.Message);
        }

        [Fact]
        public void CriarHistorico_SemDescricao_DeveLancarExcecao()
        {
            // Arrange
            var chamadoId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new HistoricoChamado(
                    chamadoId,
                    TipoAcaoChamado.Criacao,
                    "",
                    usuarioId));
            Assert.Equal(
                "A descrição do histórico é obrigatória.",
                exception.Message);
        }

        [Fact]
        public void CriarHistorico_ComAcaoInvalida_DeveLancarExcecao()
        {
            // Arrange
            var chamadoId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var acaoInvalida = (TipoAcaoChamado)999;

            // Act & Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                new HistoricoChamado(
                    chamadoId,
                    acaoInvalida,
                    "Chamado criado.",
                    usuarioId));

            Assert.Equal(
                "A ação do histórico é inválida. (Parameter 'acao')",
                exception.Message);
        }
    }
}
