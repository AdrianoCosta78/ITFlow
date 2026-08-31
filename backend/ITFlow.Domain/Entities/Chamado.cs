using ITFlow.Domain.Enums;
using ITFlow.Domain.Services;

namespace ITFlow.Domain.Entities
{
    public class Chamado
    {
        public Guid Id { get; private set; }

        public string Titulo { get; private set; }
        public string Descricao { get; private set; }

        public Guid SolicitanteId { get; private set; }
        public Usuario Solicitante { get; private set; } = null!;
        public Guid CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;
        public Guid? EquipeId { get; private set; }
        public Equipe? Equipe { get; private set; }
        public Guid? TecnicoResponsavelId { get; private set; }
        public Usuario? TecnicoResponsavel { get; private set; }
        public Urgencia Urgencia { get; private set; }
        public Impacto Impacto { get; private set; }
        public Prioridade Prioridade { get; private set; }
        public StatusChamado Status { get; private set; }

        public string? Solucao { get; private set; }
        public string? MotivoCancelamento { get; private set; }

        public DateTime DataAbertura { get; private set; }

        private Chamado()
        {
            Titulo = string.Empty;
            Descricao = string.Empty;
        }

        public Chamado(
            string titulo,
            string descricao,
            Urgencia urgencia,
            Impacto impacto,
            Guid solicitanteId,
            Guid categoriaId,
            Guid? equipeId = null)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException(
                    "O título do chamado é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new ArgumentException(
                    "A descrição do chamado é obrigatória.");
            }

            if (solicitanteId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O solicitante do chamado é obrigatório.");
            }

            if (categoriaId == Guid.Empty)
            {
                throw new ArgumentException(
                    "A categoria do chamado é obrigatória.");
            }

            Id = Guid.NewGuid();

            Titulo = titulo;
            Descricao = descricao;

            SolicitanteId = solicitanteId;
            CategoriaId = categoriaId;
            EquipeId = equipeId;

            Urgencia = urgencia;
            Impacto = impacto;

            Prioridade = PrioridadeCalculator.Calcular(
                urgencia,
                impacto);

            Status = StatusChamado.Aberto;

            DataAbertura = DateTime.UtcNow;
        }
        
        public void Assumir(Guid tecnicoId)
        {
            if (tecnicoId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O técnico responsável é obrigatório.");
            }

            if (Status != StatusChamado.Aberto)
            {
                throw new InvalidOperationException(
                    "Somente chamados abertos podem ser assumidos.");
            }

            TecnicoResponsavelId = tecnicoId;
            Status = StatusChamado.EmAnalise;
        }

        public void IniciarAtendimento()
        {
            if (Status != StatusChamado.EmAnalise)
            {
                throw new InvalidOperationException(
                    "Somente chamados em análise podem iniciar atendimento.");
            }

            Status = StatusChamado.EmAtendimento;
        }

        public void AguardarUsuario()
        {
            if (Status != StatusChamado.EmAtendimento)
            {
                throw new InvalidOperationException(
                    "Somente chamados em atendimento podem aguardar usuário.");
            }

            Status = StatusChamado.AguardandoUsuario;
        }

        public void RetomarAtendimento()
        {
            if (Status != StatusChamado.AguardandoUsuario)
            {
                throw new InvalidOperationException(
                    "Somente chamados aguardando usuário podem retomar atendimento.");
            }

            Status = StatusChamado.EmAtendimento;
        }

        public void Resolver(string solucao)
        {
            if (Status != StatusChamado.EmAtendimento)
            {
                throw new InvalidOperationException(
                    "Somente chamados em atendimento podem ser resolvidos.");
            }

            if (string.IsNullOrWhiteSpace(solucao))
            {
                throw new ArgumentException(
                    "A solução do chamado é obrigatória.");
            }

            Solucao = solucao;
            Status = StatusChamado.Resolvido;
        }

        public void Fechar()
        {
            if (Status != StatusChamado.Resolvido)
            {
                throw new InvalidOperationException(
                    "Somente chamados resolvidos podem ser fechados.");
            }

            Status = StatusChamado.Fechado;
        }

        public void RetornarParaAtendimento()
        {
            if (Status != StatusChamado.Resolvido)
            {
                throw new InvalidOperationException(
                    "Somente chamados resolvidos podem retornar para atendimento.");
            }

            Status = StatusChamado.EmAtendimento;
        }

        public void Cancelar(string motivo)
        {
            if (Status != StatusChamado.Aberto)
            {
                throw new InvalidOperationException(
                    "Somente chamados abertos podem ser cancelados.");
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new ArgumentException(
                    "O motivo do cancelamento é obrigatório.");
            }

            MotivoCancelamento = motivo;
            Status = StatusChamado.Cancelado;
        }
    }
}