
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;

public class EmbarcacaosController : Controller
{
    private readonly PortoDbContext _context;

    public EmbarcacaosController(PortoDbContext context)
    {
        _context = context;
    }

    // GET: EMBARCACAOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Embarcacao.ToListAsync());
    }

    // GET: EMBARCACAOS/Details/5
    public async Task<IActionResult> Details(int? idembarcacao)
    {
        if (idembarcacao == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao
            .FirstOrDefaultAsync(m => m.IdEmbarcacao == idembarcacao);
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
    public async Task<IActionResult> Create([Bind("IdEmbarcacao,NomeEmbarcacao,numeroIMO,bandeira,TipoEmbarcacao,capacidadeCarga,comprimento,calado,situacaoOperacional")] Embarcacao embarcacao)
    {
        if (ModelState.IsValid)
        {
            _context.Add(embarcacao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(embarcacao);
    }

    // GET: EMBARCACAOS/Edit/5
    public async Task<IActionResult> Edit(int? idembarcacao)
    {
        if (idembarcacao == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao.FindAsync(idembarcacao);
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
    public async Task<IActionResult> Edit(int? idembarcacao, [Bind("IdEmbarcacao,NomeEmbarcacao,numeroIMO,bandeira,TipoEmbarcacao,capacidadeCarga,comprimento,calado,situacaoOperacional")] Embarcacao embarcacao)
    {
        if (idembarcacao != embarcacao.IdEmbarcacao)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(embarcacao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmbarcacaoExists(embarcacao.IdEmbarcacao))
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
        return View(embarcacao);
    }

    // GET: EMBARCACAOS/Delete/5
    public async Task<IActionResult> Delete(int? idembarcacao)
    {
        if (idembarcacao == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao
            .FirstOrDefaultAsync(m => m.IdEmbarcacao == idembarcacao);
        if (embarcacao == null)
        {
            return NotFound();
        }

        return View(embarcacao);
    }

    // POST: EMBARCACAOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idembarcacao)
    {
        var embarcacao = await _context.Embarcacao.FindAsync(idembarcacao);
        if (embarcacao != null)
        {
            _context.Embarcacao.Remove(embarcacao);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmbarcacaoExists(int? idembarcacao)
    {
        return _context.Embarcacao.Any(e => e.IdEmbarcacao == idembarcacao);
    }
}
