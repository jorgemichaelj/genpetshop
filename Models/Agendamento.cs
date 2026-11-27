namespace petshop.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; }
        public string Status { get; set; } = "Agendado";
        public string? Observacoes { get; set; }
        public int AnimalId { get; set; }
        public int ServicoId { get; set; }
        public int ProfissionalId { get; set; }
        public Animal Animal { get; set; } = null!;
        public Servico Servico { get; set; } = null!;
        public Profissional Profissional { get; set; } = null!;
        public Atendimento? Atendimento { get; set; }
    }
}
