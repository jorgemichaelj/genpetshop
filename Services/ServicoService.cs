using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class ServicoService : IServicoService
    {
        private readonly IServicoRepository _servicoRepository;

        public ServicoService(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public Task<List<Servico>> ListarAsync() => _servicoRepository.ListarAsync();

        public Task<Servico?> ObterPorIdAsync(int id) => _servicoRepository.ObterPorIdAsync(id);

        public async Task<(bool Sucesso, string? Erro)> CadastrarAsync(Servico servico)
        {
            if (servico.Preco < 0)
                return (false, "O preço do serviço não pode ser negativo.");

            if (servico.DuracaoMinutos <= 0)
                return (false, "A duração do serviço deve ser maior que zero.");

            await _servicoRepository.AdicionarAsync(servico);
            return (true, null);
        }
        public Task AtualizarAsync(Servico servico) => _servicoRepository.AtualizarAsync(servico);

        public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
        {
            try { await _servicoRepository.ExcluirAsync(id); return (true, null); }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException) { return (false, "Este registro está vinculado a outros dados e não pode ser apagado."); }
        }

    }
}
