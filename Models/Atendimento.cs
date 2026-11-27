namespace petshop.Models
{
    public class Atendimento
    {
        public int Id { get; set; }
        public DateTime DataRealizacao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorCobrado { get; set; }
        public int AgendamentoId { get; set; }
        public Agendamento Agendamento { get; set; } = null!;
    }
}
