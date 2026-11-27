using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class TutorRepository : ITutorRepository
    {
        private readonly PetshopContext _context;

        public TutorRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Tutor>> ListarAsync()
            => await _context.Tutores.AsNoTracking().Include(t => t.Animais).OrderBy(t => t.Nome).ToListAsync();

        public async Task<Tutor?> ObterPorIdAsync(int id)
            => await _context.Tutores.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

        public async Task AdicionarAsync(Tutor tutor)
        {
            _context.Tutores.Add(tutor);
            await _context.SaveChangesAsync();
        }
        public async Task AtualizarAsync(Tutor tutor)
        {
            _context.Entry(tutor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var tutor = await _context.Tutores.FindAsync(id);
            if (tutor is null) return;
            _context.Tutores.Remove(tutor);
            await _context.SaveChangesAsync();
        }
    }
}
