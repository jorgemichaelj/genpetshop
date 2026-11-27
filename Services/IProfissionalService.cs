using petshop.Models;

namespace petshop.Services
{
    public interface IProfissionalService
    {
        Task<List<Profissional>> ListarAsync();
        Task<Profissional?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Erro)> CadastrarAsync(Profissional profissional);
        Task AtualizarAsync(Profissional profissional);
        Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
    }
}
