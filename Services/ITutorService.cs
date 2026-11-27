using petshop.Models;

namespace petshop.Services
{
    public interface ITutorService
    {
        Task<List<Tutor>> ListarAsync();
        Task<Tutor?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Erro)> CadastrarAsync(Tutor tutor);
        Task AtualizarAsync(Tutor tutor);
        Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
    }
}
