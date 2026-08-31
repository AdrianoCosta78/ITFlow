using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.UnitTests.Domain
{
    public class ChamadoTests
    {
        [Fact]
        public void CriarChamado_DeveIniciarComStatusAberto()
        {
            // Arrange
            var titulo = "Não consigo acessar a internet";
            var descricao = "O computador esta conectado à rede, mas não acessa a internet.";

            // Act
            var chamado = new Chamado(titulo, descricao, Urgencia.Alta, Impacto.Baixo, Guid.NewGuid(), Guid.NewGuid());
            // Assert
            Assert.Equal(StatusChamado.Aberto, chamado.Status);

        }

        [Fact]
        public void CriarChamado_DeveCalcularPrioridadeAutomaticamente()
        {
            //Arrange
            var titulo = "Não consigo acessar a internet";
            var descricao = "O computador está conectdo à rede, mas não acessa a internet";

            //Act
            var chamado = new Chamado(
                titulo,
                descricao,
                Urgencia.Alta,
                Impacto.Alto,
                Guid.NewGuid(),
                Guid.NewGuid());

            //Assert
            Assert.Equal(
                Prioridade.Critica,
                chamado.Prioridade);
        }

        [Fact]
        public void CriarChamado_SemTitulo_DeveLancarExcecao()
        {
            // Arrange
            var titulo = "";
            var descricao = "Computador sem acesso à internet.";

            // Act
            var excecao = Assert.Throws<ArgumentException>(() =>
                new Chamado(
                    titulo,
                    descricao,
                    Urgencia.Alta,
                    Impacto.Baixo,
                    Guid.NewGuid(),
                    Guid.NewGuid()));

            // Assert
            Assert.Equal(
                "O título do chamado é obrigatório.",
                excecao.Message);
        }

        [Fact]
        public void CriarChamado_SemDescricao_DeveLancarExcecao()
        {
            // Arrange
            var titulo = "Não consigo acessar a internet";
            var descricao = "";
            // Act
            var excecao = Assert.Throws<ArgumentException>(() =>
                new Chamado(
                    titulo,
                    descricao,
                    Urgencia.Alta,
                    Impacto.Baixo,
                    Guid.NewGuid(),
                    Guid.NewGuid()));
            // Assert
            Assert.Equal(
                "A descrição do chamado é obrigatória.",
                excecao.Message);
        }

        [Fact]
        public void Assumir_ChamadoAberto_DeveAlterarStatusParaEmAnalise()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());    
              

            var tecnicoId = Guid.NewGuid();

            // Act
            chamado.Assumir(tecnicoId);

            // Assert
            Assert.Equal(
                StatusChamado.EmAnalise,
                chamado.Status);
            
            Assert.Equal(
                tecnicoId,
                chamado.TecnicoResponsavelId);
        }

        [Fact]
        public void Assumir_ComTecnicoIdVazio_DeveLancarExcecao()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            var tecnicoId = Guid.Empty;

            // Act
            var excecao = Assert.Throws<ArgumentException>(() =>
                chamado.Assumir(tecnicoId));

            // Assert
            Assert.Equal(
                "O técnico responsável é obrigatório.",
                excecao.Message);
        }

        [Fact]
        public void Assumir_ChamadoQueNaoEstaAberto_DeveLancarExcecao()
        {
            //Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());
            
            var primeiroTecnicoId = Guid.NewGuid();
            var segundoTEcnicoId = Guid.NewGuid();

            chamado.Assumir(primeiroTecnicoId);

            //Act
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                chamado.Assumir(segundoTEcnicoId));

            //Assert
            Assert.Equal(
                "Somente chamados abertos podem ser assumidos.",
                excecao.Message);

        }

        [Fact]
        public void IniciarAtendimento_ChamadoEmAnalise_DeveAlterarStatusParaEmAtendimento()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());
                

            var tecnicoId = Guid.NewGuid();

            chamado.Assumir(tecnicoId);

            // Act
            chamado.IniciarAtendimento();

            // Assert
            Assert.Equal(
                StatusChamado.EmAtendimento,
                chamado.Status);
        }

        [Fact]
        public void IniciarAtendimento_ChamadoForaDeAnalise_DeveLancarExcecao()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            // Act
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                chamado.IniciarAtendimento());

            // Assert
            Assert.Equal(
                "Somente chamados em análise podem iniciar atendimento.",
                excecao.Message);
        }

        [Fact]
        public void AguardarUsuario_ChamadoEmAtendimento_DeveAlterarStatusParaAguardandoUsuario()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            chamado.Assumir(Guid.NewGuid());
            chamado.IniciarAtendimento();

            // Act
            chamado.AguardarUsuario();

            // Assert
            Assert.Equal(
                StatusChamado.AguardandoUsuario,
                chamado.Status);
        }

        [Fact]
        public void RetomarAtendimento_ChamadoAguardandoUsuario_DeveAlterarStatusParaEmAtendimento()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            chamado.Assumir(Guid.NewGuid());
            chamado.IniciarAtendimento();
            chamado.AguardarUsuario();

            // Act
            chamado.RetomarAtendimento();

            // Assert
            Assert.Equal(
                StatusChamado.EmAtendimento,
                chamado.Status);
        }

        [Fact]
        public void Resolver_ChamadoEmAtendimento_DeveAlterarStatusParaResolvido()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            chamado.Assumir(Guid.NewGuid());
            chamado.IniciarAtendimento();

            var solucao = "Configuração de rede ajustada e conexão restabelecida.";

            // Act
            chamado.Resolver(solucao);

            // Assert
            Assert.Equal(
                StatusChamado.Resolvido,
                chamado.Status);

            Assert.Equal(
                solucao,
                chamado.Solucao);
        }

        [Fact]
        public void Fechar_ChamadoResolvido_DeveAlterarStatusParaFechado()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            chamado.Assumir(Guid.NewGuid());
            chamado.IniciarAtendimento();
            chamado.Resolver(
                "Configuração de rede ajustada e conexão restabelecida.");

            // Act
            chamado.Fechar();

            // Assert
            Assert.Equal(
                StatusChamado.Fechado,
                chamado.Status);
        }

        [Fact]
        public void RetornarParaAtendimento_ChamadoResolvido_DeveAlterarStatusParaEmAtendimento()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            chamado.Assumir(Guid.NewGuid());
            chamado.IniciarAtendimento();
            chamado.Resolver(
                "Configuração de rede ajustada e conexão restabelecida.");

            // Act
            chamado.RetornarParaAtendimento();

            // Assert
            Assert.Equal(
                StatusChamado.EmAtendimento,
                chamado.Status);
        }

        [Fact]
        public void Cancelar_ChamadoAberto_DeveAlterarStatusParaCancelado()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            // Act
            chamado.Cancelar(
                "O problema foi resolvido antes do atendimento.");

            // Assert
            Assert.Equal(
                StatusChamado.Cancelado,
                chamado.Status);

            Assert.Equal(
                "O problema foi resolvido antes do atendimento.",
                chamado.MotivoCancelamento);
        }

        [Fact]
        public void Cancelar_SemMotivo_DeveLancarExcecao()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());
            // Act
            var excecao = Assert.Throws<ArgumentException>(() =>
                chamado.Cancelar(""));
            // Assert
            Assert.Equal(
                "O motivo do cancelamento é obrigatório.",
                excecao.Message);
        }

        [Fact]
        public void Cancelar_ChamadoQueNaoEstaAberto_DeveLancarExcecao()
        {
            // Arrange
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());
            chamado.Assumir(Guid.NewGuid());
            // Act
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                chamado.Cancelar("O problema foi resolvido antes do atendimento."));
            // Assert
            Assert.Equal(
                "Somente chamados abertos podem ser cancelados.",
                excecao.Message);
        }

        [Fact]
        public void CriarChamado_DeveGerarIdValido()
        {
            // Arrange & Act
            var chamado = new Chamado(
                "Não consigo acessar a internet",
                "O computador está conectado à rede, mas não acessa a internet.",
                Urgencia.Alta,
                Impacto.Baixo,
                Guid.NewGuid(),
                Guid.NewGuid());

            // Assert
            Assert.NotEqual(
                Guid.Empty,
                chamado.Id);
        }
    }
}
