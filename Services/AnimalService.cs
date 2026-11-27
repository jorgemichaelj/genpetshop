using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _animalRepository;
        private readonly ITutorRepository _tutorRepository;

        public AnimalService(IAnimalRepository animalRepository, ITutorRepository tutorRepository)
        {
            _animalRepository = animalRepository;
            _tutorRepository = tutorRepository;
        }

        public Task<List<Animal>> ListarAsync() => _animalRepository.ListarAsync();

        public Task<Animal?> ObterPorIdAsync(int id) => _animalRepository.ObterPorIdAsync(id);

        public async Task<(bool Sucesso, string? Erro)> CadastrarAsync(Animal animal)
        {
            var tutorExiste = await _tutorRepository.ObterPorIdAsync(animal.TutorId);
            if (tutorExiste is null)
                return (false, "Tutor selecionado não existe.");

            await _animalRepository.AdicionarAsync(animal);
            return (true, null);
        }
        public Task AtualizarAsync(Animal animal) => _animalRepository.AtualizarAsync(animal);

        public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
        {
            try { await _animalRepository.ExcluirAsync(id); return (true, null); }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException) { return (false, "Este registro está vinculado a outros dados e não pode ser apagado."); }
        }

    }
}
