using Microsoft.AspNetCore.Mvc;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class ProfissionaisController : Controller
    {
        private readonly IProfissionalService _profissionalService;

        public ProfissionaisController(IProfissionalService profissionalService)
        {
            _profissionalService = profissionalService;
        }

        public async Task<IActionResult> Index()
        {
            var profissionais = await _profissionalService.ListarAsync();
            return View(profissionais);
        }

        [HttpGet]
        public IActionResult Novo()
        {
            return View(new NovoProfissionalViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Novo(NovoProfissionalViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var profissional = new Profissional
            {
                Nome = model.Nome.Trim(),
                Especialidade = model.Especialidade?.Trim() ?? string.Empty,
                Telefone = model.Telefone?.Trim() ?? string.Empty
            };

            var (sucesso, erro) = await _profissionalService.CadastrarAsync(profissional);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var item = await _profissionalService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            var model = new NovoProfissionalViewModel
            { Nome = item.Nome, Especialidade = item.Especialidade, Telefone = item.Telefone };
            ViewBag.Id = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, NovoProfissionalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(model);
            }
            var item = await _profissionalService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            item.Nome = model.Nome; item.Especialidade = model.Especialidade; item.Telefone = model.Telefone;
            await _profissionalService.AtualizarAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var (sucesso, erro) = await _profissionalService.ExcluirAsync(id);
            if (!sucesso) TempData["Erro"] = erro;
            return RedirectToAction(nameof(Index));
        }

    }
}