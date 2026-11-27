using petshop.Models;
using petshop.Repositories;

namespace petshop.Services
{
    public class AgendamentoService : IAgendamentoService
    {
        private readonly IAgendamentoRepository _agendamentoRepository;
        private readonly IAnimalRepository _animalRepository;
        private readonly IServicoRepository _servicoRepository;
        private readonly IProfissionalRepository _profissionalRepository;

        public AgendamentoService(
            IAgendamentoRepository agendamentoRepository,
            IAnimalRepository animalRepository,
            IServicoRepository servicoRepository,
            IProfissionalRepository profissionalRepository)
        {
            _agendamentoRepository = agendamentoRepository;
            _animalRepository = animalRepository;
            _servicoRepository = servicoRepository;
            _profissionalRepository = profissionalRepository;
        }

        public Task<List<Agendamento>> ListarAsync() => _agendamentoRepository.ListarAsync();

        public Task<Agendamento?> ObterPorIdAsync(int id) => _agendamentoRepository.ObterPorIdAsync(id);

        public async Task<(bool Sucesso, string? Erro)> AgendarAsync(Agendamento agendamento)
        {
            if (agendamento.DataHora <= DateTime.Now)
                return (false, "A data e hora do agendamento devem ser futuras.");

            if (await _animalRepository.ObterPorIdAsync(agendamento.AnimalId) is null)
                return (false, "O animal selecionado não existe.");

            if (await _servicoRepository.ObterPorIdAsync(agendamento.ServicoId) is null)
                return (false, "O serviço selecionado não existe.");

            if (await _profissionalRepository.ObterPorIdAsync(agendamento.ProfissionalId) is null)
                return (false, "O profissional selecionado não existe.");
            var conflito = await _agendamentoRepository.ExisteConflitoProfissionalAsync(
                agendamento.ProfissionalId,
                agendamento.DataHora
            );

            if (conflito)
                return (false, "Este profissional já possui um atendimento agendado neste horário.");

            await _agendamentoRepository.AdicionarAsync(agendamento);
            return (true, null);
        }

        public async Task<(bool Sucesso, string? Erro)> AtualizarStatusAsync(int id, string status)
        {
            var statusPermitidos = new[] { "Agendado", "Confirmado", "Cancelado" };
            if (!statusPermitidos.Contains(status, StringComparer.Ordinal))
                return (false, "Status de agendamento inválido.");

            var agendamento = await _agendamentoRepository.ObterPorIdAsync(id);
            if (agendamento is null)
                return (false, "Agendamento não encontrado.");

            if (agendamento.Status is "Concluido" or "Cancelado")
                return (false, "Esse agendamento não pode mais ter o status alterado.");

            await _agendamentoRepository.AtualizarStatusAsync(id, status);
            return (true, null);
        }
    }
}
