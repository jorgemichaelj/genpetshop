using petshop.Models;

namespace petshop.Repositories
{
    public interface IAnimalRepository
    {
        Task<List<Animal>> ListarAsync();
        Task<Animal?> ObterPorIdAsync(int id);
        Task<List<Animal>> ListarPorTutorAsync(int tutorId);
        Task AdicionarAsync(Animal animal);
        Task AtualizarAsync(Animal animal);
        Task ExcluirAsync(int id);
    }
}
