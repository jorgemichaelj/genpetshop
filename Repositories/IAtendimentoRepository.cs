using petshop.Models;

namespace petshop.Repositories
{
    public interface IAtendimentoRepository
    {
        Task<List<Atendimento>> ListarAsync();
        Task<Atendimento?> ObterPorAgendamentoAsync(int agendamentoId);
        Task AdicionarAsync(Atendimento atendimento);
    }
}
