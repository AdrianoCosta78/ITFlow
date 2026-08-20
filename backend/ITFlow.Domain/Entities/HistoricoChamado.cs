using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Enums;

namespace ITFlow.Domain.Entities
{
    public class HistoricoChamado
    {
        public Guid Id { get; private set; }
        public Guid ChamadoId { get; private set; }
        public TipoAcaoChamado Acao { get; private set; }
        public string Descricao { get; private set; }
        public Guid UsuarioId { get; private set; }
        public DateTime DataHora { get; private set; }

        public HistoricoChamado(
            Guid chamadoId,
            TipoAcaoChamado acao,
            string descricao,
            Guid usuarioId)
        {
            

            Id = Guid.NewGuid();
            ChamadoId = chamadoId;
            Acao = acao;
            Descricao = descricao;
            UsuarioId = usuarioId;
            DataHora = DateTime.UtcNow;

            if (ChamadoId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O chamado é obrigatório.");
            }
            if (UsuarioId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O usuário responsável é obrigatório.");
            }
            if (string.IsNullOrWhiteSpace(Descricao))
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
        }

        
    }
}
