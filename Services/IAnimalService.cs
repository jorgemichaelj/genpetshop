using petshop.Models;

namespace petshop.Services
{
    public interface IAnimalService
    {
        Task<List<Animal>> ListarAsync();
        Task<Animal?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Erro)> CadastrarAsync(Animal animal);
        Task AtualizarAsync(Animal animal);
        Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
    }
}
