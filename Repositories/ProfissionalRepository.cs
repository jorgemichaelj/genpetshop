using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class ProfissionalRepository : IProfissionalRepository
    {
        private readonly PetshopContext _context;

        public ProfissionalRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Profissional>> ListarAsync()
            => await _context.Profissionais.AsNoTracking().OrderBy(p => p.Nome).ToListAsync();

        public async Task<Profissional?> ObterPorIdAsync(int id)
            => await _context.Profissionais.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public async Task AdicionarAsync(Profissional profissional)
        {
            _context.Profissionais.Add(profissional);
            await _context.SaveChangesAsync();
        }
        public async Task AtualizarAsync(Profissional profissional)
        {
            _context.Entry(profissional).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var profissional = await _context.Profissionais.FindAsync(id);
            if (profissional is null) return;
            _context.Profissionais.Remove(profissional);
            await _context.SaveChangesAsync();
        }
    }
}
