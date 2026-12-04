
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;

public class CargasController : Controller
{
    private readonly PortoDbContext _context;

    public CargasController(PortoDbContext context)
    {
        _context = context;
    }

    // GET: CARGAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Carga.ToListAsync());
    }

    // GET: CARGAS/Details/5
    public async Task<IActionResult> Details(int? idcarga)
    {
        if (idcarga == null)
        {
            return NotFound();
        }

        var carga = await _context.Carga
            .FirstOrDefaultAsync(m => m.idCarga == idcarga);
        if (carga == null)
        {
            return NotFound();
        }

        return View(carga);
    }

    // GET: CARGAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CARGAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("idCarga,descricaoCarga,tipoCarga,pesoCarga,quantidadeCarga,unidadeMedida,origemCarga,destinoCarga,cnpjEmpresa")] Carga carga)
    {
        if (ModelState.IsValid)
        {
            _context.Add(carga);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(carga);
    }

    // GET: CARGAS/Edit/5
    public async Task<IActionResult> Edit(int? idcarga)
    {
        if (idcarga == null)
        {
            return NotFound();
        }

        var carga = await _context.Carga.FindAsync(idcarga);
        if (carga == null)
        {
            return NotFound();
        }
        return View(carga);
    }

    // POST: CARGAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idcarga, [Bind("idCarga,descricaoCarga,tipoCarga,pesoCarga,quantidadeCarga,unidadeMedida,origemCarga,destinoCarga,cnpjEmpresa")] Carga carga)
    {
        if (idcarga != carga.idCarga)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(carga);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CargaExists(carga.idCarga))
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
        return View(carga);
    }

    // GET: CARGAS/Delete/5
    public async Task<IActionResult> Delete(int? idcarga)
    {
        if (idcarga == null)
        {
            return NotFound();
        }

        var carga = await _context.Carga
            .FirstOrDefaultAsync(m => m.idCarga == idcarga);
        if (carga == null)
        {
            return NotFound();
        }

        return View(carga);
    }

    // POST: CARGAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idcarga)
    {
        var carga = await _context.Carga.FindAsync(idcarga);
        if (carga != null)
        {
            _context.Carga.Remove(carga);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CargaExists(int? idcarga)
    {
        return _context.Carga.Any(e => e.idCarga == idcarga);
    }
}
