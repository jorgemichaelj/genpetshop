using Microsoft.EntityFrameworkCore;
using petshop.Data;
using petshop.Models;

namespace petshop.Repositories
{
    public class AtendimentoRepository : IAtendimentoRepository
    {
        private readonly PetshopContext _context;

        public AtendimentoRepository(PetshopContext context)
        {
            _context = context;
        }

        public async Task<List<Atendimento>> ListarAsync()
            => await _context.Atendimentos
                .AsNoTracking()
                .Include(a => a.Agendamento).ThenInclude(ag => ag.Animal).ThenInclude(an => an.Tutor)
                .Include(a => a.Agendamento).ThenInclude(ag => ag.Servico)
                .Include(a => a.Agendamento).ThenInclude(ag => ag.Profissional)
                .OrderByDescending(a => a.DataRealizacao)
                .ToListAsync();

        public async Task<Atendimento?> ObterPorAgendamentoAsync(int agendamentoId)
            => await _context.Atendimentos
                .AsNoTracking()
                .Include(a => a.Agendamento)
                .FirstOrDefaultAsync(a => a.AgendamentoId == agendamentoId);

        public async Task AdicionarAsync(Atendimento atendimento)
        {
            _context.Atendimentos.Add(atendimento);
            await _context.SaveChangesAsync();
        }
    }
}
