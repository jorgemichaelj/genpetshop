using System.ComponentModel.DataAnnotations;

namespace petshop.ViewModels
{
    public class NovoServicoViewModel
    {
        [Required(ErrorMessage = "Informe o nome do serviço.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do serviço")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "Informe o preço do serviço.")]
        [Range(0, 99999.99, ErrorMessage = "O preço não pode ser negativo.")]
        [Display(Name = "Preço (R$)")]
        public decimal? Preco { get; set; }

        [Required(ErrorMessage = "Informe a duração em minutos.")]
        [Range(1, 999, ErrorMessage = "A duração deve ser maior que zero.")]
        [Display(Name = "Duração (minutos)")]
        public int? DuracaoMinutos { get; set; }
    }
}
