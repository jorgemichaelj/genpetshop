using petshop.Models;

namespace petshop.Repositories
{
    public interface IServicoRepository
    {
        Task<List<Servico>> ListarAsync();
        Task<Servico?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Servico servico);
        Task AtualizarAsync(Servico servico);
        Task ExcluirAsync(int id);
    }
}
