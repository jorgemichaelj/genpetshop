using petshop.Models;

namespace petshop.Repositories
{
    public interface IProfissionalRepository
    {
        Task<List<Profissional>> ListarAsync();
        Task<Profissional?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Profissional profissional);
        Task AtualizarAsync(Profissional profissional);
        Task ExcluirAsync(int id);
    }
}
