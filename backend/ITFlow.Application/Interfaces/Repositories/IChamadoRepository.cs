using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;

namespace ITFlow.Application.Interfaces.Repositories
{
    public interface IChamadoRepository
    {
        Task AdicionarAsync(Chamado chamado);

        Task <Chamado?> ObterPorIdAsync(Guid id);

        Task <IReadOnlyList<Chamado>> ListarAsync();

        Task AtualizarAsync(Chamado chamado);
    }
}
