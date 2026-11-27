using Microsoft.AspNetCore.Mvc;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class TutoresController : Controller
    {
        private readonly ITutorService _tutorService;

        public TutoresController(ITutorService tutorService)
        {
            _tutorService = tutorService;
        }

        public async Task<IActionResult> Index()
        {
            var tutores = await _tutorService.ListarAsync();
            return View(tutores);
        }

        [HttpGet]
        public IActionResult Novo()
        {
            return View(new NovoTutorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Novo(NovoTutorViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var tutor = new Tutor
            {
                Nome = model.Nome.Trim(),
                Telefone = model.Telefone.Trim(),
                Email = model.Email.Trim(),
                CPF = model.CPF.Trim()
            };

            var (sucesso, erro) = await _tutorService.CadastrarAsync(tutor);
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
            var item = await _tutorService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            var model = new NovoTutorViewModel
            { Nome = item.Nome, Telefone = item.Telefone, Email = item.Email, CPF = item.CPF };
            ViewBag.Id = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, NovoTutorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(model);
            }
            var item = await _tutorService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            item.Nome = model.Nome; item.Telefone = model.Telefone; item.Email = model.Email; item.CPF = model.CPF;
            await _tutorService.AtualizarAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var (sucesso, erro) = await _tutorService.ExcluirAsync(id);
            if (!sucesso) TempData["Erro"] = erro;
            return RedirectToAction(nameof(Index));
        }

    }
}