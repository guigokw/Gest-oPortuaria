
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;
using GestaoPortuaria.Services;
using GestãoPortuaria.Enum;

public class AtracacaosController : Controller
{
    private readonly PortoDbContext _context;
    private readonly AtracacaoService _atracacaoService;

    public AtracacaosController(PortoDbContext context, AtracacaoService atracacaoService)
    {
        _context = context;
        _atracacaoService = atracacaoService;
    }

    // GET: ATRACACAOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Atracacao.ToListAsync());
    }

    // GET: ATRACACAOS/Details/5
    public async Task<IActionResult> Details(int? idatracacao)
    {
        if (idatracacao == null)
        {
            return NotFound();
        }

        var atracacao = await _context.Atracacao
            .FirstOrDefaultAsync(m => m.idAtracacao == idatracacao);
        if (atracacao == null)
        {
            return NotFound();
        }

        return View(atracacao);
    }


    // GET: ATRACACAOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ATRACACAOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("idAtracacao,ImoEmbarcacao,idBerco,dataAtracacaoPrevistoChegada,dataAtracacaoPrevistoSaida")] Atracacao atracacao)
    {
        var errosValidacao = await _atracacaoService.ValidarAtracacaoAsync(atracacao);

        foreach (var erro in errosValidacao)
        {
            ModelState.AddModelError(string.Empty, erro);
        }

        if (ModelState.IsValid)
        {
            atracacao.situacaoAtracacao = SituacaoAtracacao.previsto;
            _context.Add(atracacao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(atracacao);
    }

    // GET: ATRACACAOS/Edit/5
    public async Task<IActionResult> Edit(int? idatracacao)
    {
        if (idatracacao == null)
        {
            return NotFound();
        }

        var atracacao = await _context.Atracacao.FindAsync(idatracacao);
        if (atracacao == null)
        {
            return NotFound();
        }
        return View(atracacao);
    }

    // POST: ATRACACAOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idatracacao, [Bind("idAtracacao,ImoEmbarcacao,idBerco,dataAtracacaoPrevistoChegada,dataAtracacaoReaisChegada,dataAtracacaoPrevistoSaida,dataAtracacaoReaisSaida,situacaoAtracacao")] Atracacao atracacao)
    {
        if (idatracacao != atracacao.idAtracacao)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(atracacao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AtracacaoExists(atracacao.idAtracacao))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(atracacao);
    }

    // GET: ATRACACAOS/Delete/5
    public async Task<IActionResult> Delete(int? idatracacao)
    {
        if (idatracacao == null)
        {
            return NotFound();
        }

        var atracacao = await _context.Atracacao
            .FirstOrDefaultAsync(m => m.idAtracacao == idatracacao);
        if (atracacao == null)
        {
            return NotFound();
        }

        return View(atracacao);
    }

    // POST: ATRACACAOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idatracacao)
    {
        var atracacao = await _context.Atracacao.FindAsync(idatracacao);
        if (atracacao != null)
        {
            _context.Atracacao.Remove(atracacao);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> RegistrarChegada(int? idatracacao)
    {
        if (idatracacao == null)
        {
            return NotFound();
        }
        var atracacao = await _context.Atracacao.FindAsync(idatracacao);
        if (atracacao == null)
        {
            return NotFound();
        }

        var berco = _atracacaoService.GetBercoById(atracacao.idBerco);
        var embarcacao = _atracacaoService.GetEmbarcacaoByImo(atracacao.ImoEmbarcacao);

        atracacao.dataAtracacaoReaisChegada = DateTimeOffset.Now;
        atracacao.situacaoAtracacao = SituacaoAtracacao.atracado;
        berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.ocupado;
        embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.atracada;
        _context.Update(atracacao);
        _context.Update(berco);
        _context.Update(embarcacao);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> RegistrarSaida(int? idatracacao)
    {
        if (idatracacao == null)
        {
            return NotFound();
        }
        var atracacao = await _context.Atracacao.FindAsync(idatracacao);
        if (atracacao == null)
        {
            return NotFound();
        }

        if (atracacao.dataAtracacaoReaisChegada == null)
        {
            ModelState.AddModelError(string.Empty, "Não é possível registrar a saída pois a embarcação ainda não chegou");
            return View(atracacao);
        }


        if (atracacao.dataAtracacaoReaisChegada >= DateTimeOffset.Now)
        {
           ModelState.AddModelError(string.Empty, "A data real de saída deve ser posterior à data real de chegada.");
        }

        var berco = _atracacaoService.GetBercoById(atracacao.idBerco);
        var embarcacao = _atracacaoService.GetEmbarcacaoByImo(atracacao.ImoEmbarcacao);


        atracacao.dataAtracacaoReaisSaida = DateTimeOffset.Now;
        atracacao.situacaoAtracacao = SituacaoAtracacao.operacao_concluida;
        berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.livre;
        embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.navegacao;
        _context.Update(atracacao);
        _context.Update(berco);
        _context.Update(embarcacao);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AtracacaoExists(int? idatracacao)
    {
        return _context.Atracacao.Any(e => e.idAtracacao == idatracacao);
    }
}
