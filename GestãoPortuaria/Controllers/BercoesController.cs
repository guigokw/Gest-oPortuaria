
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;

public class BercoesController : Controller
{
    private readonly PortoDbContext _context;

    public BercoesController(PortoDbContext context)
    {
        _context = context;
    }

    // GET: BERCOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Berco.ToListAsync());
    }

    // GET: BERCOS/Details/5 aqui é o detalhe do berço, onde você pode ver as informações detalhadas de um berço específico como consultar a disponibilidade.
    public async Task<IActionResult> Details(int? idberco)
    {
        if (idberco == null)
        {
            return NotFound();
        }

        var berco = await _context.Berco
            .FirstOrDefaultAsync(m => m.IdBerco == idberco);
        if (berco == null)
        {
            return NotFound();
        }

        return View(berco);
    }

    // GET: BERCOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: BERCOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdBerco,nomeBerco,comprimentoBerco,profundidadeBerco,caladoMaximoPermitido,tipoOperacaoBerco,situacaoOperacionalBerco")] Berco berco)
    {
        if (ModelState.IsValid)
        {
            _context.Add(berco);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(berco);
    }

    // GET: BERCOS/Edit/5
    public async Task<IActionResult> Edit(int? idberco)
    {
        if (idberco == null)
        {
            return NotFound();
        }

        var berco = await _context.Berco.FindAsync(idberco);
        if (berco == null)
        {
            return NotFound();
        }
        return View(berco);
    }

    // POST: BERCOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idberco, [Bind("IdBerco,nomeBerco,comprimentoBerco,profundidadeBerco,caladoMaximoPermitido,tipoOperacaoBerco,situacaoOperacionalBerco")] Berco berco)
    {
        if (idberco != berco.IdBerco)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(berco);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BercoExists(berco.IdBerco))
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
        return View(berco);
    }

    // GET: BERCOS/Delete/5
    public async Task<IActionResult> Delete(int? idberco)
    {
        if (idberco == null)
        {
            return NotFound();
        }

        var berco = await _context.Berco
            .FirstOrDefaultAsync(m => m.IdBerco == idberco);
        if (berco == null)
        {
            return NotFound();
        }

        return View(berco);
    }

    // POST: BERCOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idberco)
    {
        var berco = await _context.Berco.FindAsync(idberco);
        if (berco != null)
        {
            _context.Berco.Remove(berco);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ConsultarHistoricoUtilizacao(int? idberco) {
        if (idberco == null)
        {
            return NotFound();
        }
        var berco = await _context.Berco
            .FirstOrDefaultAsync(m => m.IdBerco == idberco);
        if (berco == null)
        {
            return NotFound();
        }
        var historicoAtracacoes = await _context.Atracacao
            .Where(a => a.idBerco == idberco)
            .ToListAsync();
        var viewModel = new HistoricoUtilizacaoViewModel
        {
            Berco = berco,
            HistoricoAtracacoes = historicoAtracacoes
        };
        return View(viewModel);
    }

    public async Task<IActionResult> InativarBercos(int? idberco)
    {
        if (idberco == null)
        {
            return NotFound();
        }
        var berco = await _context.Berco.FindAsync(idberco);
        if (berco == null)
        {
            return NotFound();
        }
        berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.interditado;
        _context.Update(berco);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    private bool BercoExists(int? idberco)
    {
        return _context.Berco.Any(e => e.IdBerco == idberco);
    }
}
