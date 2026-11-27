using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using petshop.Models;
using petshop.Services;
using petshop.ViewModels;

namespace petshop.Controllers
{
    public class AnimaisController : Controller
    {
        private readonly IAnimalService _animalService;
        private readonly ITutorService _tutorService;

        public AnimaisController(IAnimalService animalService, ITutorService tutorService)
        {
            _animalService = animalService;
            _tutorService = tutorService;
        }

        public async Task<IActionResult> Index()
        {
            var animais = await _animalService.ListarAsync();
            return View(animais);
        }

        [HttpGet]
        public async Task<IActionResult> Novo()
        {
            var model = new NovoAnimalViewModel
            {
                Tutores = await CarregarTutoresAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Novo(NovoAnimalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Tutores = await CarregarTutoresAsync();
                return View(model);
            }

            var animal = new Animal
            {
                Nome = model.Nome.Trim(),
                Especie = model.Especie.Trim(),
                Raca = model.Raca?.Trim() ?? string.Empty,
                Porte = model.Porte?.Trim() ?? string.Empty,
                DataNascimento = model.DataNascimento,
                TutorId = model.TutorId!.Value
            };

            var (sucesso, erro) = await _animalService.CadastrarAsync(animal);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                model.Tutores = await CarregarTutoresAsync();
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> CarregarTutoresAsync()
        {
            var tutores = await _tutorService.ListarAsync();
            return tutores.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = $"{t.Nome} ({t.Telefone})"
            }).ToList();
        }
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var item = await _animalService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            var model = new NovoAnimalViewModel
            { Nome = item.Nome, Especie = item.Especie, Raca = item.Raca, Porte = item.Porte, DataNascimento = item.DataNascimento, TutorId = item.TutorId };
            model.Tutores = await CarregarTutoresAsync();
            ViewBag.Id = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, NovoAnimalViewModel model)
        {
            if (!ModelState.IsValid)
            {
            model.Tutores = await CarregarTutoresAsync();
                ViewBag.Id = id;
                return View(model);
            }
            var item = await _animalService.ObterPorIdAsync(id);
            if (item is null) return NotFound();
            item.Nome = model.Nome; item.Especie = model.Especie; item.Raca = model.Raca; item.Porte = model.Porte; item.DataNascimento = model.DataNascimento; item.TutorId = model.TutorId!.Value;
            await _animalService.AtualizarAsync(item);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var (sucesso, erro) = await _animalService.ExcluirAsync(id);
            if (!sucesso) TempData["Erro"] = erro;
            return RedirectToAction(nameof(Index));
        }

    }
}
