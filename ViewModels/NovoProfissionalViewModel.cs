using System.ComponentModel.DataAnnotations;

namespace petshop.ViewModels
{
    public class NovoProfissionalViewModel
    {
        [Required(ErrorMessage = "Informe o nome do profissional.")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
        [Display(Name = "Nome completo")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "A especialidade deve ter no máximo 100 caracteres.")]
        [Display(Name = "Especialidade")]
        public string? Especialidade { get; set; }

        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }
    }
}
