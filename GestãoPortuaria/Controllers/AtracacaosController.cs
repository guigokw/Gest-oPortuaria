
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;

public class AtracacaosController : Controller
{
    private readonly PortoDbContext _context;

    public AtracacaosController(PortoDbContext context)
    {
        _context = context;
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
    public async Task<IActionResult> Create([Bind("idAtracacao,ImoEmbarcacao,idBerco,dataAtracacaoPrevistoChegada,dataAtracacaoReaisChegada,dataAtracacaoPrevistoSaida,dataAtracacaoReaisSaida,situacaoAtracacao")] Atracacao atracacao)
    {
        if (ModelState.IsValid)
        {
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

    private bool AtracacaoExists(int? idatracacao)
    {
        return _context.Atracacao.Any(e => e.idAtracacao == idatracacao);
    }
}
