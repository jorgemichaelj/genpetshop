using petshop.Models;

namespace petshop.Services
{
    public interface IAgendamentoService
    {
        Task<List<Agendamento>> ListarAsync();
        Task<Agendamento?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Erro)> AgendarAsync(Agendamento agendamento);
        Task<(bool Sucesso, string? Erro)> AtualizarStatusAsync(int id, string status);
    }
}
