using petshop.Models;

namespace petshop.Repositories
{
    public interface IAgendamentoRepository
    {
        Task<List<Agendamento>> ListarAsync();
        Task<Agendamento?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Agendamento agendamento);
        Task AtualizarStatusAsync(int id, string status);
        Task<bool> ExisteConflitoProfissionalAsync(int profissionalId, DateTime dataHora, int? ignorarId = null);
    }
}
