using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class ServicoRepository : IServicoRepository
    {
        private readonly PetshopContext _context;

        public ServicoRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Servico>> ListarAsync()
            => await _context.Servicos.AsNoTracking().OrderBy(s => s.Nome).ToListAsync();

        public async Task<Servico?> ObterPorIdAsync(int id)
            => await _context.Servicos.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

        public async Task AdicionarAsync(Servico servico)
        {
            _context.Servicos.Add(servico);
            await _context.SaveChangesAsync();
        }
        public async Task AtualizarAsync(Servico servico)
        {
            _context.Entry(servico).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico is null) return;
            _context.Servicos.Remove(servico);
            await _context.SaveChangesAsync();
        }
    }
}
