
using Microsoft.AspNetCore.Mvc;
using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Authorization;

namespace GestãoPortuaria.Controllers
{
    [Authorize]
    public class AtracacaosController : Controller
    {
        private readonly AtracacaoService _atracacaoService;

        public AtracacaosController(AtracacaoService atracacaoService)
        {
            _atracacaoService = atracacaoService;
        }

        // GET: Atracacaos (Visão Geral)
        public async Task<IActionResult> Index()
        {
            var atracacoes = await _atracacaoService.ListarTodasAsync();
            return View(atracacoes);
        }

        // GET: Atracacaos/Details/5
        public async Task<IActionResult> Details(int? idatracacao)
        {
            if (idatracacao == null) return NotFound();

            var atracacao = await _atracacaoService.ObterPorIdAsync(idatracacao.Value);
            if (atracacao == null) return NotFound();

            return View(atracacao);
        }

        // GET: Atracacaos/Create (Agendar atracação)
        public IActionResult Create()
        {
            return View();
        }

        // POST: Atracacaos/Create (Agendar atracação)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("idAtracacao,ImoEmbarcacao,idBerco,dataAtracacaoPrevistoChegada,dataAtracacaoPrevistoSaida")] Atracacao atracacao)
        {
            var errosValidacao = await _atracacaoService.ValidarAgendamentoAsync(atracacao);

            foreach (var erro in errosValidacao)
            {
                ModelState.AddModelError(string.Empty, erro);
            }

            if (ModelState.IsValid)
            {
                await _atracacaoService.AgendarAtracacaoAsync(atracacao);
                TempData["Sucesso"] = "Atracação agendada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            return View(atracacao);
        }

        // GET: Atracacaos/Edit/5
        public async Task<IActionResult> Edit(int? idatracacao)
        {
            if (idatracacao == null) return NotFound();

            var atracacao = await _atracacaoService.ObterPorIdAsync(idatracacao.Value);
            if (atracacao == null) return NotFound();

            return View(atracacao);
        }

        // POST: Atracacaos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idatracacao, [Bind("idAtracacao,ImoEmbarcacao,idBerco,dataAtracacaoPrevistoChegada,dataAtracacaoReaisChegada,dataAtracacaoPrevistoSaida,dataAtracacaoReaisSaida,situacaoAtracacao")] Atracacao atracacao)
        {
            if (idatracacao != atracacao.idAtracacao) return NotFound();

            var errosValidacao = await _atracacaoService.ValidarAgendamentoAsync(atracacao, isEdicao: true);

            foreach (var erro in errosValidacao)
            {
                ModelState.AddModelError(string.Empty, erro);
            }

            if (ModelState.IsValid)
            {
                var atualizado = await _atracacaoService.AtualizarAtracacaoAsync(atracacao);
                if (!atualizado) return NotFound();

                return RedirectToAction(nameof(Index));
            }
            return View(atracacao);
        }

        // GET: Atracacaos/Delete/5
        public async Task<IActionResult> Delete(int? idatracacao)
        {
            if (idatracacao == null) return NotFound();

            var atracacao = await _atracacaoService.ObterPorIdAsync(idatracacao.Value);
            if (atracacao == null) return NotFound();

            return View(atracacao);
        }

        // POST: Atracacaos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? idatracacao)
        {
            if (idatracacao != null)
            {
                await _atracacaoService.RemoverAtracacaoAsync(idatracacao.Value);
            }
            return RedirectToAction(nameof(Index));
        }

        // Funcionalidade: Registrar chegada
        [HttpPost]
        public async Task<IActionResult> RegistrarChegada(int? idatracacao)
        {
            if (idatracacao == null) return NotFound();

            var (sucesso, erro) = await _atracacaoService.RegistrarChegadaAsync(idatracacao.Value);
            if (!sucesso)
            {
                if (erro == "Não encontrado") return NotFound();
                TempData["Erro"] = erro;
                return RedirectToAction(nameof(ConsultarProgramacaoFutura));
            }

            TempData["Sucesso"] = "Chegada registrada com sucesso!";
            return RedirectToAction(nameof(ConsultarAtracoesAtuais));
        }

        // Funcionalidade: Registrar saída
        [HttpPost]
        public async Task<IActionResult> RegistrarSaida(int? idatracacao)
        {
            if (idatracacao == null) return NotFound();

            var (sucesso, erro) = await _atracacaoService.RegistrarSaidaAsync(idatracacao.Value);
            if (!sucesso)
            {
                if (erro == "Não encontrado") return NotFound();
                TempData["Erro"] = erro;
                return RedirectToAction(nameof(ConsultarAtracoesAtuais));
            }

            TempData["Sucesso"] = "Saída registrada e operação concluída!";
            return RedirectToAction(nameof(ConsultarHistorico));
        }

        // Funcionalidade: Consultar atracações atuais
        public async Task<IActionResult> ConsultarAtracoesAtuais()
        {
            var atuais = await _atracacaoService.ConsultarAtracoesAtuaisAsync();
            return View(nameof(Index), atuais);
        }

        // Funcionalidade: Consultar programação futura
        public async Task<IActionResult> ConsultarProgramacaoFutura()
        {
            var futuras = await _atracacaoService.ConsultarProgramacaoFuturaAsync();
            return View(nameof(Index), futuras);
        }

        // Funcionalidade: Consultar histórico
        public async Task<IActionResult> ConsultarHistorico()
        {
            var historico = await _atracacaoService.ConsultarHistoricoAsync();
            return View(nameof(Index), historico);
        }
    }
}

