using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class AgendamentoRepository : IAgendamentoRepository
    {
        private readonly PetshopContext _context;

        public AgendamentoRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Agendamento>> ListarAsync()
            => await _context.Agendamentos
                .AsNoTracking()
                .Include(a => a.Animal).ThenInclude(an => an.Tutor)
                .Include(a => a.Servico)
                .Include(a => a.Profissional)
                .Include(a => a.Atendimento)
                .OrderByDescending(a => a.DataHora)
                .ToListAsync();

        public async Task<Agendamento?> ObterPorIdAsync(int id)
            => await _context.Agendamentos
                .AsNoTracking()
                .Include(a => a.Animal).ThenInclude(an => an.Tutor)
                .Include(a => a.Servico)
                .Include(a => a.Profissional)
                .Include(a => a.Atendimento)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task AdicionarAsync(Agendamento agendamento)
        {
            _context.Agendamentos.Add(agendamento);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarStatusAsync(int id, string status)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento is not null)
            {
                agendamento.Status = status;
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> ExisteConflitoProfissionalAsync(int profissionalId, DateTime dataHora, int? ignorarId = null)
            => await _context.Agendamentos
                .AnyAsync(a =>
                    a.ProfissionalId == profissionalId &&
                    a.DataHora == dataHora &&
                    a.Status != "Cancelado" &&
                    (ignorarId == null || a.Id != ignorarId));
    }
}
