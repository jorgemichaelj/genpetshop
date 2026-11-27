using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class AgendamentosController : Controller
    {
        private readonly IAgendamentoService _agendamentoService;
        private readonly IAnimalService _animalService;
        private readonly IServicoService _servicoService;
        private readonly IProfissionalService _profissionalService;

        public AgendamentosController(
            IAgendamentoService agendamentoService,
            IAnimalService animalService,
            IServicoService servicoService,
            IProfissionalService profissionalService)
        {
            _agendamentoService = agendamentoService;
            _animalService = animalService;
            _servicoService = servicoService;
            _profissionalService = profissionalService;
        }

        public async Task<IActionResult> Index()
        {
            var agendamentos = await _agendamentoService.ListarAsync();
            return View(agendamentos);
        }

        [HttpGet]
        public async Task<IActionResult> Novo()
        {
            var model = new NovoAgendamentoViewModel();
            await PreencherDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Novo(NovoAgendamentoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PreencherDropdownsAsync(model);
                return View(model);
            }

            var agendamento = new Agendamento
            {
                AnimalId = model.AnimalId!.Value,
                ServicoId = model.ServicoId!.Value,
                ProfissionalId = model.ProfissionalId!.Value,
                DataHora = model.DataHora!.Value,
                Observacoes = model.Observacoes?.Trim(),
                Status = "Agendado"
            };

            var (sucesso, erro) = await _agendamentoService.AgendarAsync(agendamento);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                await PreencherDropdownsAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtualizarStatus(int id, string status)
        {
            var (sucesso, erro) = await _agendamentoService.AtualizarStatusAsync(id, status);
            if (!sucesso)
                TempData["Erro"] = erro;

            return RedirectToAction(nameof(Index));
        }

        private async Task PreencherDropdownsAsync(NovoAgendamentoViewModel model)
        {
            var animais = await _animalService.ListarAsync();
            var servicos = await _servicoService.ListarAsync();
            var profissionais = await _profissionalService.ListarAsync();

            model.Animais = animais.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = $"{a.Nome} ({a.Especie} • Tutor: {a.Tutor?.Nome ?? "N/A"})"
            }).ToList();

            model.Servicos = servicos.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = $"{s.Nome} — R$ {s.Preco:N2} ({s.DuracaoMinutos} min)"
            }).ToList();

            model.Profissionais = profissionais.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Nome} ({p.Especialidade})"
            }).ToList();
        }
    }
}