
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestãoPortuaria.Models;
using GestãoPortuaria.Data;
using GestãoPortuaria.Services;
using GestãoPortuaria.Enum;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class EmpresasController : Controller
{
    private readonly EmpresaService _empresaService;

    public EmpresasController(EmpresaService empresaService)
    {
        _empresaService = empresaService;
    }

    // GET: EMPRESAS
    public async Task<IActionResult> Index()    
    {
        return View(await _empresaService.IndexAsync());
    }

    // GET: EMPRESAS/Details/5
    public async Task<IActionResult> Details(string? cnpj)
    {
        if (cnpj == null)
        {
            return NotFound();
        }

        var empresa = await _empresaService.BuscarPeloCnpj(cnpj);
        if (empresa == null)
        {
            return NotFound();
        }

        return View(empresa);
    }

    // GET: EMPRESAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EMPRESAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CNPJ,RazaoSocial,NomeFantasia,EnderecoEmpresa,TelefoneEmpresa,EmailEmpresa,TipoEmpresa,SituacaoCadastral")] Empresa empresa)
    {
        if (ModelState.IsValid && await _empresaService.EmpresaExisteAsync(empresa.CNPJ))
        {
            ModelState.AddModelError(nameof(empresa.CNPJ), "Já existe uma empresa cadastrada com este CNPJ.");
        }

        if (ModelState.IsValid)
        {
            await _empresaService.AdicionarEmpresaAsync(empresa);
            return RedirectToAction(nameof(Index));
        }
        return View(empresa);
    }

    // GET: EMPRESAS/Edit/5
    public async Task<IActionResult> Edit(string? cnpj)
    {
        if (cnpj == null)
        {
            return NotFound();
        }

        var empresa = await _empresaService.BuscarPeloCnpj(cnpj);
        if (empresa == null)
        {
            return NotFound();
        }
        return View(empresa);
    }

    // POST: EMPRESAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromQuery] string? cnpj, [Bind("CNPJ,RazaoSocial,NomeFantasia,EnderecoEmpresa,TelefoneEmpresa,EmailEmpresa,TipoEmpresa,SituacaoCadastral")] Empresa empresa)
    {
        if (cnpj != empresa.CNPJ)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var (sucesso, erro) = await _empresaService.AtualizarEmpresaAsync(empresa);
                if (!sucesso)
                {
                    if (erro == "Empresa não encontrada.") return NotFound();
                    ModelState.AddModelError(string.Empty, erro);
                    return View(empresa);
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _empresaService.EmpresaExisteAsync(empresa.CNPJ))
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
        return View(empresa);
    }

    // GET: EMPRESAS/Delete/5
    public async Task<IActionResult> Delete(string? cnpj)
    {
        if (cnpj == null)
        {
            return NotFound();
        }

        var empresa = await _empresaService.BuscarPeloCnpj(cnpj);
        if (empresa == null)
        {
            return NotFound();
        }

        return View(empresa);
    }

    // POST: EMPRESAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj)) return NotFound();

        var empresa = await _empresaService.BuscarPeloCnpj(cnpj);
        if (empresa == null) return NotFound();

        var (sucesso, erro) = await _empresaService.RemoverEmpresaAsync(empresa);
        if (!sucesso) TempData["Erro"] = erro;
        else TempData["Sucesso"] = "Empresa excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ConsultarEmpresasPorTipo(TipoEmpresa tipoEmpresa)
    {
        var empresas = await _empresaService.ConsultarEmpresasPorTipo(tipoEmpresa);
        return View("Index", empresas);
    }

    public async Task<IActionResult> ConsultarEmpresasPorSituacao(SituacaoCadastralEmpresa situacaoCadastral)
    {
        var empresas = await _empresaService.ConsultarEmpresasPorSituacao(situacaoCadastral);
        return View("Index", empresas);
    }

    public async Task<IActionResult> ConsultarOperacoesRelacionadas(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj) || !await _empresaService.EmpresaExisteAsync(cnpj)) return NotFound();
        ViewData["CNPJ"] = cnpj;
        var operacoes = await _empresaService.ConsultarOperacoesRelacionadas(cnpj);
        return View("OperacoesRelacionadas", operacoes);
    }

    public async Task<IActionResult> ConsultarCargasPorEmpresa(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj) || !await _empresaService.EmpresaExisteAsync(cnpj)) return NotFound();
        ViewData["CNPJ"] = cnpj;
        var cargas = await _empresaService.ConsultarCargasPorEmpresa(cnpj);
        return View("CargasRelacionadas", cargas);
    }

    public async Task<IActionResult> PesquisarPorCnpj(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj)) return RedirectToAction(nameof(Index));
        var empresa = await _empresaService.BuscarPeloCnpj(cnpj.Trim());
        if (empresa == null)
        {
            TempData["Erro"] = "Nenhuma empresa encontrada com o CNPJ informado.";
            return RedirectToAction(nameof(Index));
        }
        return View("Details", empresa);
    }

    public Task<IActionResult> BuscarOperacoesRelacionadas(string? cnpj)
    {
        return ConsultarOperacoesRelacionadas(cnpj);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> InativarEmpresa(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj)) return NotFound();
        var (sucesso, erro) = await _empresaService.InativarEmpresa(cnpj);
        if (!sucesso)
        {
            if (erro == "Empresa não encontrada.") return NotFound();
            TempData["Erro"] = erro;
        }
        else TempData["Sucesso"] = "Empresa inativada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

}
