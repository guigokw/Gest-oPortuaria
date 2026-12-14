using Microsoft.AspNetCore.Mvc;
using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Authorization;

namespace GestãoPortuaria.Controllers
{
    [Authorize]
    public class BercoesController : Controller
    {
        private readonly BercoService _bercoService;

        public BercoesController(BercoService bercoService)
        {
            _bercoService = bercoService;
        }

        // GET: Bercoes
        public async Task<IActionResult> Index()
        {
            return View(await _bercoService.ListarTodosAsync());
        }

        // GET: Bercoes/Details/5
        public async Task<IActionResult> Details(int? idberco)
        {
            if (idberco == null) return NotFound();

            var berco = await _bercoService.ObterPorIdAsync(idberco.Value);
            if (berco == null) return NotFound();

            return View(berco);
        }

        // GET: Bercoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bercoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdBerco,nomeBerco,comprimentoBerco,profundidadeBerco,caladoMaximoPermitido,tipoOperacaoBerco,situacaoOperacionalBerco")] Berco berco)
        {
            var errosValidacao = await _bercoService.ValidarBercoAsync(berco);
            foreach (var erro in errosValidacao)
                ModelState.AddModelError(string.Empty, erro);

            if (ModelState.IsValid)
            {
                await _bercoService.CriarBercoAsync(berco);
                return RedirectToAction(nameof(Index));
            }
            return View(berco);
        }

        // GET: Bercoes/Edit/5
        public async Task<IActionResult> Edit(int? idberco)
        {
            if (idberco == null) return NotFound();

            var berco = await _bercoService.ObterPorIdAsync(idberco.Value);
            if (berco == null) return NotFound();

            return View(berco);
        }

        // POST: Bercoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idberco, [Bind("IdBerco,nomeBerco,comprimentoBerco,profundidadeBerco,caladoMaximoPermitido,tipoOperacaoBerco,situacaoOperacionalBerco")] Berco berco)
        {
            if (idberco != berco.IdBerco) return NotFound();

            var errosValidacao = await _bercoService.ValidarBercoAsync(berco, isEdicao: true);
            foreach (var erro in errosValidacao)
                ModelState.AddModelError(string.Empty, erro);

            if (ModelState.IsValid)
            {
                var atualizado = await _bercoService.AtualizarBercoAsync(berco);
                if (!atualizado) return NotFound();

                return RedirectToAction(nameof(Index));
            }
            return View(berco);
        }

        // GET: Bercoes/Delete/5
        public async Task<IActionResult> Delete(int? idberco)
        {
            if (idberco == null) return NotFound();

            var berco = await _bercoService.ObterPorIdAsync(idberco.Value);
            if (berco == null) return NotFound();

            return View(berco);
        }

        // POST: Bercoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? idberco)
        {
            if (idberco == null) return NotFound();

            var (sucesso, erro) = await _bercoService.RemoverBercoAsync(idberco.Value);
            if (!sucesso)
            {
                if (erro == "Não encontrado") return NotFound();
                TempData["Erro"] = erro;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ConsultarHistoricoUtilizacao(int? idberco)
        {
            if (idberco == null) return NotFound();

            var viewModel = await _bercoService.ConsultarHistoricoUtilizacaoAsync(idberco.Value);
            if (viewModel == null) return NotFound();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> InativarBercos(int? idberco)
        {
            if (idberco == null) return NotFound();

            var (sucesso, erro) = await _bercoService.InativarBercoAsync(idberco.Value);
            if (!sucesso)
            {
                if (erro == "Não encontrado") return NotFound();
                TempData["Erro"] = erro;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
