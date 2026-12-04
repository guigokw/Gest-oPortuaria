
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;

public class OperacaoPortuariasController : Controller
{
    private readonly PortoDbContext _context;

    public OperacaoPortuariasController(PortoDbContext context)
    {
        _context = context;
    }

    // GET: OPERACAOPORTUARIAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.OperacaoPortuaria.ToListAsync());
    }

    // GET: OPERACAOPORTUARIAS/Details/5
    public async Task<IActionResult> Details(int? idoperacaoportuaria)
    {
        if (idoperacaoportuaria == null)
        {
            return NotFound();
        }

        var operacaoportuaria = await _context.OperacaoPortuaria
            .FirstOrDefaultAsync(m => m.idOperacaoPortuaria == idoperacaoportuaria);
        if (operacaoportuaria == null)
        {
            return NotFound();
        }

        return View(operacaoportuaria);
    }

    // GET: OPERACAOPORTUARIAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: OPERACAOPORTUARIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("idOperacaoPortuaria,tipoOperacaoPortuaria,IMOembarcacao,idAtracacao,idCarga,CpfFuncionario,dataHoraInicioOperacao,dataHoraFimOperacao,situacaoOperacaoPortuaria")] OperacaoPortuaria operacaoportuaria)
    {
        if (ModelState.IsValid)
        {
            _context.Add(operacaoportuaria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(operacaoportuaria);
    }

    // GET: OPERACAOPORTUARIAS/Edit/5
    public async Task<IActionResult> Edit(int? idoperacaoportuaria)
    {
        if (idoperacaoportuaria == null)
        {
            return NotFound();
        }

        var operacaoportuaria = await _context.OperacaoPortuaria.FindAsync(idoperacaoportuaria);
        if (operacaoportuaria == null)
        {
            return NotFound();
        }
        return View(operacaoportuaria);
    }

    // POST: OPERACAOPORTUARIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idoperacaoportuaria, [Bind("idOperacaoPortuaria,tipoOperacaoPortuaria,IMOembarcacao,idAtracacao,idCarga,CpfFuncionario,dataHoraInicioOperacao,dataHoraFimOperacao,situacaoOperacaoPortuaria")] OperacaoPortuaria operacaoportuaria)
    {
        if (idoperacaoportuaria != operacaoportuaria.idOperacaoPortuaria)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(operacaoportuaria);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OperacaoPortuariaExists(operacaoportuaria.idOperacaoPortuaria))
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
        return View(operacaoportuaria);
    }

    // GET: OPERACAOPORTUARIAS/Delete/5
    public async Task<IActionResult> Delete(int? idoperacaoportuaria)
    {
        if (idoperacaoportuaria == null)
        {
            return NotFound();
        }

        var operacaoportuaria = await _context.OperacaoPortuaria
            .FirstOrDefaultAsync(m => m.idOperacaoPortuaria == idoperacaoportuaria);
        if (operacaoportuaria == null)
        {
            return NotFound();
        }

        return View(operacaoportuaria);
    }

    // POST: OPERACAOPORTUARIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idoperacaoportuaria)
    {
        var operacaoportuaria = await _context.OperacaoPortuaria.FindAsync(idoperacaoportuaria);
        if (operacaoportuaria != null)
        {
            _context.OperacaoPortuaria.Remove(operacaoportuaria);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OperacaoPortuariaExists(int? idoperacaoportuaria)
    {
        return _context.OperacaoPortuaria.Any(e => e.idOperacaoPortuaria == idoperacaoportuaria);
    }
}
