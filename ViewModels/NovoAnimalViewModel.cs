using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace petshop.ViewModels
{
    public class NovoAnimalViewModel
    {
        [Required(ErrorMessage = "Informe o nome do animal.")]
        [StringLength(80, ErrorMessage = "O nome deve ter no máximo 80 caracteres.")]
        [Display(Name = "Nome do animal")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a espécie.")]
        [StringLength(50, ErrorMessage = "A espécie deve ter no máximo 50 caracteres.")]
        [Display(Name = "Espécie")]
        public string Especie { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "A raça deve ter no máximo 80 caracteres.")]
        [Display(Name = "Raça")]
        public string? Raca { get; set; }

        [Display(Name = "Porte")]
        public string? Porte { get; set; }

        [Display(Name = "Data de nascimento")]
        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }

        [Required(ErrorMessage = "Selecione o tutor responsável.")]
        [Display(Name = "Tutor responsável")]
        public int? TutorId { get; set; }

        public List<SelectListItem> Tutores { get; set; } = new();
    }
}
