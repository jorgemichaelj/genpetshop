namespace petshop.Models
{
    public class Profissional
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especialidade { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    }
}
