using petshop.Models;

namespace petshop.Repositories
{
    public interface ITutorRepository
    {
        Task<List<Tutor>> ListarAsync();
        Task<Tutor?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Tutor tutor);
        Task AtualizarAsync(Tutor tutor);
        Task ExcluirAsync(int id);
    }
}
