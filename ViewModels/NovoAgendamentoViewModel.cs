using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace petshop.ViewModels
{
    public class NovoAgendamentoViewModel
    {
        [Required(ErrorMessage = "Selecione o animal.")]
        [Display(Name = "Animal")]
        public int? AnimalId { get; set; }

        [Required(ErrorMessage = "Selecione o serviço.")]
        [Display(Name = "Serviço")]
        public int? ServicoId { get; set; }

        [Required(ErrorMessage = "Selecione o profissional.")]
        [Display(Name = "Profissional")]
        public int? ProfissionalId { get; set; }

        [Required(ErrorMessage = "Informe a data e hora do agendamento.")]
        [Display(Name = "Data e hora")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? DataHora { get; set; }

        [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
        [Display(Name = "Observações")]
        public string? Observacoes { get; set; }
        public List<SelectListItem> Animais { get; set; } = new();
        public List<SelectListItem> Servicos { get; set; } = new();
        public List<SelectListItem> Profissionais { get; set; } = new();
    }
}
