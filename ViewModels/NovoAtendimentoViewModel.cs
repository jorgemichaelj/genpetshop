using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace petshop.ViewModels
{
    public class NovoAtendimentoViewModel
    {
        [Required(ErrorMessage = "Selecione o agendamento.")]
        [Display(Name = "Agendamento")]
        public int? AgendamentoId { get; set; }

        [Required(ErrorMessage = "Informe a descrição do atendimento.")]
        [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
        [Display(Name = "Descrição do atendimento")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o valor cobrado.")]
        [Range(0, 99999.99, ErrorMessage = "O valor não pode ser negativo.")]
        [Display(Name = "Valor cobrado (R$)")]
        public decimal? ValorCobrado { get; set; }
        public List<SelectListItem> Agendamentos { get; set; } = new();
    }
}
