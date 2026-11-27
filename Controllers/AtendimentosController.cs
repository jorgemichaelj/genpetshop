using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class AtendimentosController : Controller
    {
        private readonly IAtendimentoService _atendimentoService;
        private readonly IAgendamentoService _agendamentoService;

        public AtendimentosController(
            IAtendimentoService atendimentoService,
            IAgendamentoService agendamentoService)
        {
            _atendimentoService = atendimentoService;
            _agendamentoService = agendamentoService;
        }
        public async Task<IActionResult> Index()
        {
            var atendimentos = await _atendimentoService.ListarAsync();
            return View(atendimentos);
        }
        [HttpGet]
        public async Task<IActionResult> Registrar(int? agendamentoId)
        {
            var model = new NovoAtendimentoViewModel
            {
                AgendamentoId = agendamentoId,
                Agendamentos = await CarregarAgendamentosElegiveisAsync()
            };

            if (agendamentoId.HasValue)
            {
                var agendamento = await _agendamentoService.ObterPorIdAsync(agendamentoId.Value);
                if (agendamento != null)
                {
                    model.ValorCobrado = agendamento.Servico?.Preco;
                    model.Descricao = $"Atendimento do serviço {agendamento.Servico?.Nome} realizado para o pet {agendamento.Animal?.Nome}.";
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(NovoAtendimentoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Agendamentos = await CarregarAgendamentosElegiveisAsync();
                return View(model);
            }

            var atendimento = new Atendimento
            {
                AgendamentoId = model.AgendamentoId!.Value,
                Descricao = model.Descricao.Trim(),
                ValorCobrado = model.ValorCobrado!.Value
            };

            var (sucesso, erro) = await _atendimentoService.RegistrarAsync(atendimento);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                model.Agendamentos = await CarregarAgendamentosElegiveisAsync();
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> CarregarAgendamentosElegiveisAsync()
        {
            var agendamentos = await _agendamentoService.ListarAsync();
            return agendamentos
                .Where(a => a.Status == "Confirmado" && a.Atendimento is null)
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"#{a.Id:D3} - {a.Animal?.Nome} ({a.Servico?.Nome}) com {a.Profissional?.Nome} em {a.DataHora:dd/MM/yyyy HH:mm} [Status: {a.Status}]"
                }).ToList();
        }
    }
}