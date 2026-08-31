using ITFlow.Domain.Enums;

namespace ITFlow.Domain.Entities
{
    public class HistoricoChamado
    {
        public Guid Id { get; private set; }
        public Guid ChamadoId { get; private set; }        
        public Chamado Chamado { get; private set; } = null!;
        public TipoAcaoChamado Acao { get; private set; }
        public string Descricao { get; private set; }
        public Guid UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; } = null!;
        public DateTime DataHora { get; private set; }

        private HistoricoChamado()
        {
            Descricao = string.Empty;
        }

        public HistoricoChamado(
            Guid chamadoId,
            TipoAcaoChamado acao,
            string descricao,
            Guid usuarioId)
        {
            if (chamadoId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O chamado é obrigatório.");
            }

            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O usuário responsável é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new ArgumentException(
                    "A descrição do histórico é obrigatória.");
            }

            if (!Enum.IsDefined(typeof(TipoAcaoChamado), acao))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(acao),
                    "A ação do histórico é inválida.");
            }

            Id = Guid.NewGuid();
            ChamadoId = chamadoId;
            Acao = acao;
            Descricao = descricao;
            UsuarioId = usuarioId;
            DataHora = DateTime.UtcNow;
        }
    }
}