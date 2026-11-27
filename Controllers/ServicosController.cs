using Microsoft.AspNetCore.Mvc;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class ServicosController : Controller
    {
        private readonly IServicoService _servicoService;

        public ServicosController(IServicoService servicoService)
        {
            _servicoService = servicoService;
        }

        public async Task<IActionResult> Index()
        {
            var servicos = await _servicoService.ListarAsync();
            return View(servicos);
        }

        [HttpGet]
        public IActionResult Novo()
        {
            return View(new NovoServicoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Novo(NovoServicoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var servico = new Servico
            {
                Nome = model.Nome.Trim(),
                Descricao = model.Descricao?.Trim() ?? string.Empty,
                Preco = model.Preco!.Value,
                DuracaoMinutos = model.DuracaoMinutos!.Value
            };

            var (sucesso, erro) = await _servicoService.CadastrarAsync(servico);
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
            var item = await _servicoService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            var model = new NovoServicoViewModel
            { Nome = item.Nome, Descricao = item.Descricao, Preco = item.Preco, DuracaoMinutos = item.DuracaoMinutos };
            ViewBag.Id = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, NovoServicoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(model);
            }
            var item = await _servicoService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            item.Nome = model.Nome; item.Descricao = model.Descricao; item.Preco = model.Preco!.Value; item.DuracaoMinutos = model.DuracaoMinutos!.Value;
            await _servicoService.AtualizarAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var (sucesso, erro) = await _servicoService.ExcluirAsync(id);
            if (!sucesso) TempData["Erro"] = erro;
            return RedirectToAction(nameof(Index));
        }

    }
}
