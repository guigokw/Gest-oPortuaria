
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;

public class FuncionariosController : Controller
{
    private readonly PortoDbContext _context;

    public FuncionariosController(PortoDbContext context)
    {
        _context = context;
    }

    // GET: FUNCIONARIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Funcionario.ToListAsync());
    }

    // GET: FUNCIONARIOS/Details/5
    public async Task<IActionResult> Details(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _context.Funcionario
            .FirstOrDefaultAsync(m => m.CPF == cpf);
        if (funcionario == null)
        {
            return NotFound();
        }

        return View(funcionario);
    }

    // GET: FUNCIONARIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FUNCIONARIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CPF,NomeFuncionario,EmailFuncionario,CargoFuncionario,dataContratacao,SituacaoFuncionario")] Funcionario funcionario)
    {
        if (ModelState.IsValid)
        {
            _context.Add(funcionario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(funcionario);
    }

    // GET: FUNCIONARIOS/Edit/5
    public async Task<IActionResult> Edit(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _context.Funcionario.FindAsync(cpf);
        if (funcionario == null)
        {
            return NotFound();
        }
        return View(funcionario);
    }

    // POST: FUNCIONARIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? cpf, [Bind("CPF,NomeFuncionario,EmailFuncionario,CargoFuncionario,dataContratacao,SituacaoFuncionario")] Funcionario funcionario)
    {
        if (cpf != funcionario.CPF)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(funcionario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncionarioExists(funcionario.CPF))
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
        return View(funcionario);
    }

    // GET: FUNCIONARIOS/Delete/5
    public async Task<IActionResult> Delete(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _context.Funcionario
            .FirstOrDefaultAsync(m => m.CPF == cpf);
        if (funcionario == null)
        {
            return NotFound();
        }

        return View(funcionario);
    }

    // POST: FUNCIONARIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? cpf)
    {
        var funcionario = await _context.Funcionario.FindAsync(cpf);
        if (funcionario != null)
        {
            _context.Funcionario.Remove(funcionario);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FuncionarioExists(string? cpf)
    {
        return _context.Funcionario.Any(e => e.CPF == cpf);
    }
}
