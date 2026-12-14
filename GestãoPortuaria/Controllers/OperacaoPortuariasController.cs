using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoPortuaria.Controllers
{
    [Authorize]
    public class OperacaoPortuariasController : Controller
    {
        private readonly OperacaoPortuariaService _operacaoPortuariaService;

        public OperacaoPortuariasController(OperacaoPortuariaService operacaoPortuariaService)
        {
            _operacaoPortuariaService = operacaoPortuariaService;
        }

        public async Task<IActionResult> Index()
        {
            var operacoes = await _operacaoPortuariaService.Index();
            return View(operacoes);
        }

        public async Task<IActionResult> Details(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            var operacaoPortuaria = await _operacaoPortuariaService.BuscarPelaIdAsync(idoperacaoportuaria.Value);
            return operacaoPortuaria == null ? NotFound() : View(operacaoPortuaria);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("idOperacaoPortuaria,tipoOperacaoPortuaria,IMOembarcacao,idAtracacao,idCarga,CpfFuncionario,dataHoraInicioOperacao,dataHoraFimOperacao,situacaoOperacaoPortuaria")] OperacaoPortuaria operacaoPortuaria)
        {
            if (!ModelState.IsValid)
            {
                return View(operacaoPortuaria);
            }

            try
            {
                await _operacaoPortuariaService.AdicionarOperacaoPortuariaAsync(operacaoPortuaria);
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                return View(operacaoPortuaria);
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                return View(operacaoPortuaria);
            }

            TempData["Sucesso"] = "Operação portuária registrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            var operacaoPortuaria = await _operacaoPortuariaService.BuscarPelaIdAsync(idoperacaoportuaria.Value);
            return operacaoPortuaria == null ? NotFound() : View(operacaoPortuaria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idoperacaoportuaria, [Bind("idOperacaoPortuaria,tipoOperacaoPortuaria,IMOembarcacao,idAtracacao,idCarga,CpfFuncionario,dataHoraInicioOperacao,dataHoraFimOperacao,situacaoOperacaoPortuaria")] OperacaoPortuaria operacaoPortuaria)
        {
            if (idoperacaoportuaria != operacaoPortuaria.idOperacaoPortuaria)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(operacaoPortuaria);
            }

            if (!await _operacaoPortuariaService.AtualizarOperacaoPortuariaAsync(operacaoPortuaria))
            {
                return NotFound();
            }

            TempData["Sucesso"] = "Operação portuária atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            var operacaoPortuaria = await _operacaoPortuariaService.BuscarPelaIdAsync(idoperacaoportuaria.Value);
            return operacaoPortuaria == null ? NotFound() : View(operacaoPortuaria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            try
            {
                await _operacaoPortuariaService.RemoverOperacaoPortuariaAsync(idoperacaoportuaria.Value);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }

            TempData["Sucesso"] = "Operação portuária removida com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ConsultarHistorico()
        {
            var operacoes = await _operacaoPortuariaService.ConsultarHistorico();
            return View(nameof(Index), operacoes);
        }

        public async Task<IActionResult> AcompanharOperacoesEmAndamento()
        {
            var operacoes = await _operacaoPortuariaService.AcompanharOperacoesEmAndamento();
            return View(nameof(Index), operacoes);
        }

        public async Task<IActionResult> ConsultarProdutividade(DateTimeOffset dataInicio, DateTimeOffset dataFim)
        {
            if (dataFim < dataInicio)
            {
                TempData["Erro"] = "A data final deve ser posterior ou igual à data inicial.";
                return RedirectToAction(nameof(Index));
            }

            var operacoes = await _operacaoPortuariaService.ConsultarProdutividade(dataInicio, dataFim);
            return View(nameof(Index), operacoes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IniciarOperacao(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            try
            {
                await _operacaoPortuariaService.IniciarOperacoes(idoperacaoportuaria.Value, DateTimeOffset.Now);
                TempData["Sucesso"] = "Operação portuária iniciada com sucesso.";
            }
            catch (ArgumentException exception)
            {
                TempData["Erro"] = exception.Message;
            }
            catch (InvalidOperationException exception)
            {
                TempData["Erro"] = exception.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizarOperacao(int? idoperacaoportuaria)
        {
            if (idoperacaoportuaria == null)
            {
                return NotFound();
            }

            try
            {
                await _operacaoPortuariaService.FinalizarOperacaoPortuaria(idoperacaoportuaria.Value, DateTimeOffset.Now);
                TempData["Sucesso"] = "Operação portuária finalizada com sucesso.";
            }
            catch (ArgumentException exception)
            {
                TempData["Erro"] = exception.Message;
            }
            catch (InvalidOperationException exception)
            {
                TempData["Erro"] = exception.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
