using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly PetshopContext _context;

        public AnimalRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Animal>> ListarAsync()
            => await _context.Animais.AsNoTracking().Include(a => a.Tutor).OrderBy(a => a.Nome).ToListAsync();

        public async Task<Animal?> ObterPorIdAsync(int id)
            => await _context.Animais.AsNoTracking().Include(a => a.Tutor).FirstOrDefaultAsync(a => a.Id == id);

        public async Task<List<Animal>> ListarPorTutorAsync(int tutorId)
            => await _context.Animais.AsNoTracking().Where(a => a.TutorId == tutorId).OrderBy(a => a.Nome).ToListAsync();

        public async Task AdicionarAsync(Animal animal)
        {
            _context.Animais.Add(animal);
            await _context.SaveChangesAsync();
        }
        public async Task AtualizarAsync(Animal animal)
        {
            _context.Entry(animal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var animal = await _context.Animais.FindAsync(id);
            if (animal is null) return;
            _context.Animais.Remove(animal);
            await _context.SaveChangesAsync();
        }
    }
}
