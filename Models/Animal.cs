namespace petshop.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public string Porte { get; set; } = string.Empty;
        public DateTime? DataNascimento { get; set; }
        public int TutorId { get; set; }
        public Tutor Tutor { get; set; } = null!;
        public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    }
}
