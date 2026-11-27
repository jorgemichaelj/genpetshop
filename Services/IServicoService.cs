using petshop.Models;

namespace petshop.Services
{
    public interface IServicoService
    {
        Task<List<Servico>> ListarAsync();
        Task<Servico?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Erro)> CadastrarAsync(Servico servico);
        Task AtualizarAsync(Servico servico);
        Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
    }
}
