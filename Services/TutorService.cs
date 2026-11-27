using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class TutorService : ITutorService
    {
        private readonly ITutorRepository _tutorRepository;

        public TutorService(ITutorRepository tutorRepository)
        {
            _tutorRepository = tutorRepository;
        }

        public Task<List<Tutor>> ListarAsync() => _tutorRepository.ListarAsync();

        public Task<Tutor?> ObterPorIdAsync(int id) => _tutorRepository.ObterPorIdAsync(id);

        public async Task<(bool Sucesso, string? Erro)> CadastrarAsync(Tutor tutor)
        {
            if (string.IsNullOrWhiteSpace(tutor.Nome))
                return (false, "Nome do tutor é obrigatório.");

            if (string.IsNullOrWhiteSpace(tutor.Email))
                return (false, "E-mail do tutor é obrigatório.");

            await _tutorRepository.AdicionarAsync(tutor);
            return (true, null);
        }
        public Task AtualizarAsync(Tutor tutor) => _tutorRepository.AtualizarAsync(tutor);

        public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
        {
            try { await _tutorRepository.ExcluirAsync(id); return (true, null); }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException) { return (false, "Este registro está vinculado a outros dados e não pode ser apagado."); }
        }

    }
}
