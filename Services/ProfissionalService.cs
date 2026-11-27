using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class ProfissionalService : IProfissionalService
    {
        private readonly IProfissionalRepository _profissionalRepository;

        public ProfissionalService(IProfissionalRepository profissionalRepository)
        {
            _profissionalRepository = profissionalRepository;
        }

        public Task<List<Profissional>> ListarAsync() => _profissionalRepository.ListarAsync();

        public Task<Profissional?> ObterPorIdAsync(int id) => _profissionalRepository.ObterPorIdAsync(id);

        public async Task<(bool Sucesso, string? Erro)> CadastrarAsync(Profissional profissional)
        {
            if (string.IsNullOrWhiteSpace(profissional.Nome))
                return (false, "Nome do profissional é obrigatório.");

            await _profissionalRepository.AdicionarAsync(profissional);
            return (true, null);
        }
        public Task AtualizarAsync(Profissional profissional) => _profissionalRepository.AtualizarAsync(profissional);

        public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
        {
            try { await _profissionalRepository.ExcluirAsync(id); return (true, null); }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException) { return (false, "Este registro está vinculado a outros dados e não pode ser apagado."); }
        }

    }
}
