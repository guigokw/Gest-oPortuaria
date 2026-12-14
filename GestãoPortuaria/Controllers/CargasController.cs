using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoPortuaria.Controllers
{
    [Authorize]
    public class CargasController : Controller
    {
        private readonly CargaService _cargaService;

        public CargasController(CargaService cargaService)
        {
            _cargaService = cargaService;
        }

        public async Task<IActionResult> Index(TipoCarga? tipoCarga, SituacaoCarga? situacaoCarga, bool apenasComHistorico = false)
        {
            ViewBag.TipoCargaSelecionado = tipoCarga?.ToString();
            ViewBag.SituacaoCargaSelecionada = situacaoCarga?.ToString();
            ViewBag.ApenasComHistorico = apenasComHistorico;

            var cargas = await _cargaService.ConsultarCargasAsync(tipoCarga, situacaoCarga, apenasComHistorico);
            return View(cargas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carga = await _cargaService.BuscarPelaIdAsync(id.Value);
            return carga == null ? NotFound() : View(carga);
        }

        public IActionResult Create()
        {
            return View(new Carga { situacaoCarga = SituacaoCarga.Manifestada });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("descricaoCarga,tipoCarga,pesoCarga,quantidadeCarga,unidadeMedida,origemCarga,destinoCarga,cnpjEmpresa,situacaoCarga")] Carga carga)
        {
            if (!ModelState.IsValid)
            {
                return View(carga);
            }

            await _cargaService.AdicionarCargaAsync(carga);
            TempData["Sucesso"] = "Carga cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carga = await _cargaService.BuscarPelaIdAsync(id.Value);
            return carga == null ? NotFound() : View(carga);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("idCarga,descricaoCarga,tipoCarga,pesoCarga,quantidadeCarga,unidadeMedida,origemCarga,destinoCarga,cnpjEmpresa,situacaoCarga")] Carga carga)
        {
            if (id != carga.idCarga)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(carga);
            }

            if (!await _cargaService.AtualizarCargaAsync(carga))
            {
                return NotFound();
            }

            TempData["Sucesso"] = "Carga atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carga = await _cargaService.BuscarPelaIdAsync(id.Value);
            return carga == null ? NotFound() : View(carga);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                if (!await _cargaService.RemoverCargaAsync(id))
                {
                    return NotFound();
                }
            }
            catch (InvalidOperationException exception)
            {
                TempData["Erro"] = exception.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Sucesso"] = "Carga removida com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
