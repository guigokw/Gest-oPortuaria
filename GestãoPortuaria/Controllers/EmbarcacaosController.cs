
using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Mvc;

public class EmbarcacaosController : Controller
{
    private readonly EmbarcacaoService _embarcacaoService;

    public EmbarcacaosController(EmbarcacaoService embarcacaoService)
    {
        _embarcacaoService = embarcacaoService;
    }

    // GET: EMBARCACAOS
    public async Task<IActionResult> Index()
    {
        return View(await _embarcacaoService.ListarTodasEmbarcacoesAsync());
    }

    // GET: EMBARCACAOS/Details/5
    public async Task<IActionResult> Details(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var embarcacao = await _embarcacaoService.BuscarEmbarcacaoPorImoAsync(numeroImo);

        if (embarcacao == null)
        {
            return NotFound();
        }

        return View(embarcacao);
    }

    // GET: EMBARCACAOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EMBARCACAOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NomeEmbarcacao,numeroIMO,bandeira,TipoEmbarcacao,capacidadeCarga,comprimento,calado,situacaoOperacional")] Embarcacao embarcacao)
    {
        var errosValidacao = await _embarcacaoService.ValidarEmbarcacaoAsync(embarcacao);
        foreach (var erro in errosValidacao)
            ModelState.AddModelError(string.Empty, erro);

        if (ModelState.IsValid)
        {
            await _embarcacaoService.AdicionarEmbarcacaoAsync(embarcacao);
            return RedirectToAction(nameof(Index));
        }
        return View(embarcacao);
    }

    // GET: EMBARCACAOS/Edit/5
    public async Task<IActionResult> Edit(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var embarcacao = await _embarcacaoService.BuscarEmbarcacaoPorImoAsync(numeroImo);
        if (embarcacao == null)
        {
            return NotFound();
        }
        return View(embarcacao);
    }

    // POST: EMBARCACAOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? numeroImo, [Bind("NomeEmbarcacao,numeroIMO,bandeira,TipoEmbarcacao,capacidadeCarga,comprimento,calado,situacaoOperacional")] Embarcacao embarcacao)
    {
        if (string.IsNullOrWhiteSpace(numeroImo) || numeroImo != embarcacao.numeroIMO)
            return NotFound();

        if (ModelState.IsValid)
        {
            var atualizado = await _embarcacaoService.AtualizarEmbarcacaoAsync(embarcacao);

            if (!atualizado)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
        return View(embarcacao);

    }

      
    

    // GET: EMBARCACAOS/Delete/5
    public async Task<IActionResult> Delete(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var embarcacao = await _embarcacaoService.BuscarEmbarcacaoPorImoAsync(numeroImo);
        if (embarcacao == null)
        {
            return NotFound();
        }

        return View(embarcacao);
    }

    // POST: EMBARCACAOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var (sucesso, erro) = await _embarcacaoService.RemoverEmbarcacaoAsync(numeroImo);
        if (!sucesso)
        {
            if (erro == "Não encontrado") return NotFound();
            TempData["Erro"] = erro;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> BuscarHistoricoAtracacoes(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var historicoAtracacoes = await _embarcacaoService.BuscarHistoricoAtracacaoAsync(numeroImo);

        if (historicoAtracacoes == null || historicoAtracacoes.Count == 0)
        {
            return NotFound("Nenhuma atracação encontrada para a embarcação especificada.");
        }
        return View(historicoAtracacoes);
    }

    public async Task<IActionResult> BuscarPorNome(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) return NotFound();

        var embarcacoes = await _embarcacaoService.BuscarEmbarcacaoPorNomeAsync(nome);

        if (embarcacoes.Count == 0)
        {
            return NotFound("Nenhuma embarcação encontrada com o nome especificado.");
        }
        return View(embarcacoes);
    }

    public async Task<IActionResult> InativarEmbarcacao(string? numeroImo)
    {
        if (string.IsNullOrWhiteSpace(numeroImo)) return NotFound();

        var (sucesso, erro) = await _embarcacaoService.InativarEmbarcacaoAsync(numeroImo);
        if (!sucesso)
        {
            if (erro == "Não encontrado") return NotFound();
            TempData["Erro"] = erro;
        }
        return RedirectToAction(nameof(Index));
    }
}
