using petshop.Models;

namespace petshop.Services
{
    public interface IAtendimentoService
    {
        Task<List<Atendimento>> ListarAsync();
        Task<(bool Sucesso, string? Erro)> RegistrarAsync(Atendimento atendimento);
    }
}
