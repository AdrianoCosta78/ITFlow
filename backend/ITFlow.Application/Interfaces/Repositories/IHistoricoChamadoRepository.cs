using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;

namespace ITFlow.Application.Interfaces.Repositories
{
    public interface IHistoricoChamadoRepository
    {
        Task AdicionarAsync(HistoricoChamado historico);

        Task<IReadOnlyList<HistoricoChamado>> ListarPorChamadoIdAsync(Guid chamadoId);
    }
}
