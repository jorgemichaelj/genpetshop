using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class AtendimentoService : IAtendimentoService
    {
        private readonly IAtendimentoRepository _atendimentoRepository;
        private readonly IAgendamentoRepository _agendamentoRepository;

        public AtendimentoService(IAtendimentoRepository atendimentoRepository, IAgendamentoRepository agendamentoRepository)
        {
            _atendimentoRepository = atendimentoRepository;
            _agendamentoRepository = agendamentoRepository;
        }

        public Task<List<Atendimento>> ListarAsync() => _atendimentoRepository.ListarAsync();

        public async Task<(bool Sucesso, string? Erro)> RegistrarAsync(Atendimento atendimento)
        {
            var agendamento = await _agendamentoRepository.ObterPorIdAsync(atendimento.AgendamentoId);

            if (agendamento is null)
                return (false, "Agendamento não encontrado.");

            if (agendamento.Atendimento is not null)
                return (false, "Este agendamento já possui um atendimento registrado.");
            if (agendamento.Status != "Confirmado")
                return (false, "Só é possível registrar atendimento para agendamentos com status 'Confirmado'.");

            atendimento.DataRealizacao = DateTime.Now;

            await _atendimentoRepository.AdicionarAsync(atendimento);
            await _agendamentoRepository.AtualizarStatusAsync(agendamento.Id, "Concluido");

            return (true, null);
        }
    }
}
