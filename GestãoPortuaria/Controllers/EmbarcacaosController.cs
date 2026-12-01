
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;
using GestãoPortuaria.Validations.SeuProjetoMvc.Validations;
using GestãoPortuaria.Enum;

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
    public async Task<IActionResult> Details(Imo7DigitosAtributte numeroImo)
    {
        if (numeroImo == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao
           .Where(m => m.numeroIMO.Contains(numeroImo.ToString()))
           .FirstOrDefaultAsync();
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
    public async Task<IActionResult> Edit(Imo7DigitosAtributte numeroImo)
    {
        if (numeroImo == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao.FindAsync(numeroImo);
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
    public async Task<IActionResult> Edit(Imo7DigitosAtributte numeroImo, [Bind("IdEmbarcacao,NomeEmbarcacao,numeroIMO,bandeira,TipoEmbarcacao,capacidadeCarga,comprimento,calado,situacaoOperacional")] Embarcacao embarcacao)
    {
        if (!embarcacao.numeroIMO.Contains(numeroImo.ToString()))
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
                if (!EmbarcacaoExists(numeroImo))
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
    public async Task<IActionResult> Delete(Imo7DigitosAtributte numeroImo)
    {
        if (numeroImo == null)
        {
            return NotFound();
        }

        var embarcacao = await _context.Embarcacao
            .FirstOrDefaultAsync(m => m.numeroIMO.Contains(numeroImo.ToString()));
        if (embarcacao == null)
        {
            return NotFound();
        }

        var atracacaoExiste = await _context.Atracacao
            .AnyAsync(a => a.ImoEmbarcacao.Contains(numeroImo.ToString()));

        if (atracacaoExiste)
        {
            ModelState.AddModelError(string.Empty, "Não é possível excluir a embarcação, pois existem atracações associadas a ela.");
            return View("DeleteError", embarcacao); // Retorna para uma view de erro personalizada
        }

        return View(embarcacao);
    }

    // POST: EMBARCACAOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Imo7DigitosAtributte numeroImo)
    {
        var embarcacao = await _context.Embarcacao.FindAsync(numeroImo);
        if (embarcacao != null)
        {
            _context.Embarcacao.Remove(embarcacao);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EmbarcacaoExists(Imo7DigitosAtributte numeroIMO)
    {
        return _context.Embarcacao.Any(e => e.numeroIMO.Contains(numeroIMO.ToString()));
    }

    public async Task<IActionResult> BuscarHistoricoAtracacoes(Imo7DigitosAtributte ImoEmbarcacao)
    {
        var historicoAtracacoes = await _context.Atracacao
            .Where(a => a.ImoEmbarcacao.Contains(ImoEmbarcacao.ToString()))
            .ToListAsync();

        if (historicoAtracacoes == null || historicoAtracacoes.Count == 0)
        {
            return NotFound("Nenhuma atracação encontrada para a embarcação especificada.");
        }
        return View(historicoAtracacoes);
    }

    public async Task<IActionResult> BuscarPorNome(string nome)
    {
        var embarcacaco = await _context.Embarcacao
            .Where( a=> a.NomeEmbarcacao.Contains(nome))
            .ToListAsync();

        if (embarcacaco == null || embarcacaco.Count == 0)
        {
            return NotFound("Nenhuma embarcação encontrada com o nome especificado.");
        }
        return View(embarcacaco);
    }

    public async Task<IActionResult> InativarEmbarcacao(Imo7DigitosAtributte numeroImo)
    {
        if (numeroImo == null)
        {
            return NotFound();
        }
        var embarcacao = await _context.Embarcacao.FindAsync(numeroImo);
        if (embarcacao == null)
        {
            return NotFound();
        }
        embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.inativa;
        _context.Update(embarcacao);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
