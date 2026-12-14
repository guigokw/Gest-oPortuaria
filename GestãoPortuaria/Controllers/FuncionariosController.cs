
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class FuncionariosController : Controller
{
    private readonly FuncionarioService _funcionarioService;

    public FuncionariosController(FuncionarioService funcionarioService)
    {
        _funcionarioService = funcionarioService;
    }

    // GET: FUNCIONARIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _funcionarioService.ListarFuncionariosAsync());
    }

    // GET: FUNCIONARIOS/Details/5
    public async Task<IActionResult> Details(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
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
        if (!ModelState.IsValid)
        {
            return View(funcionario);
        }

        if (!await _funcionarioService.AdicionarFuncionarioAsync(funcionario))
        {
            ModelState.AddModelError(nameof(funcionario.CPF), "Já existe um funcionário cadastrado com este CPF.");
            return View(funcionario);
        }

        TempData["Sucesso"] = "Funcionário cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: FUNCIONARIOS/Edit/5
    public async Task<IActionResult> Edit(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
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

        if (!ModelState.IsValid)
        {
            return View(funcionario);
        }

        try
        {
            var (sucesso, mensagem) = await _funcionarioService.AtualizarFuncionarioAsync(funcionario);
            if (!sucesso)
            {
                if (mensagem == "Funcionário não encontrado.")
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty, mensagem);
                return View(funcionario);
            }
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _funcionarioService.FuncionarioExisteAsync(funcionario.CPF))
            {
                return NotFound();
            }

            throw;
        }

        TempData["Sucesso"] = "Funcionário atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: FUNCIONARIOS/Delete/5
    public async Task<IActionResult> Delete(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }

        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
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
        if (string.IsNullOrWhiteSpace(cpf))
        {
            return NotFound();
        }

        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
        if (funcionario == null)
        {
            return NotFound();
        }

        if (!await _funcionarioService.RemoverFuncionarioAsync(cpf))
        {
            TempData["Erro"] = "Não é possível excluir este funcionário porque há operações portuárias vinculadas a ele.";
        }
        else
        {
            TempData["Sucesso"] = "Funcionário excluído com sucesso.";
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> HistoricoOperacoes(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }
        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
        if (funcionario == null)
        {
            return NotFound();
        }
        var historicoOperacoes = await _funcionarioService.ConsultarHistoricoOperacoesPorFuncionarioAsync(cpf);
        ViewBag.Titulo = "Histórico de operações";
        ViewBag.Descricao = $"Operações concluídas de {funcionario.NomeFuncionario} ({funcionario.CPF}).";
        return View("Operacoes", historicoOperacoes);
    }

    public async Task<IActionResult> OperacoesSobResponsabilidade(string? cpf)
    {
        if (cpf == null)
        {
            return NotFound();
        }
        var funcionario = await _funcionarioService.BuscarFuncionarioPeloCpfAsync(cpf);
        if (funcionario == null)
        {
            return NotFound();
        }
        var operacoesSobResponsabilidade = await _funcionarioService.ConsultarOperacoesSobResponsabilidadeAsync(cpf);
        ViewBag.Titulo = "Operações sob responsabilidade";
        ViewBag.Descricao = $"Operações em andamento de {funcionario.NomeFuncionario} ({funcionario.CPF}).";
        return View("Operacoes", operacoesSobResponsabilidade);
    }

    public async Task<IActionResult> ConsultarPorCargo(string? cargo)
    {
        if (!Enum.TryParse(cargo, true, out CargoFuncionario cargoFuncionario) || !Enum.IsDefined(cargoFuncionario))
        {
            return BadRequest("O cargo informado não é válido.");
        }

        var funcionarios = await _funcionarioService.ConsultarFuncionariosPorCargoAsync(cargoFuncionario);
        ViewBag.Cargo = cargoFuncionario;
        return View("Index", funcionarios);
    }

    public async Task<IActionResult> ConsultarOperacoesSobResponsabilidade(string? cargo)
    {
        if (!Enum.TryParse(cargo, true, out CargoFuncionario cargoFuncionario) || !Enum.IsDefined(cargoFuncionario))
        {
            return BadRequest("O cargo informado não é válido.");
        }

        var funcionarios = await _funcionarioService.ConsultarFuncionariosPorCargoAsync(cargoFuncionario);
        var operacoesSobResponsabilidade = new List<OperacaoPortuaria>();
        foreach (var funcionario in funcionarios)
        {
            var operacoes = await _funcionarioService.ConsultarOperacoesSobResponsabilidadeAsync(funcionario.CPF);
            operacoesSobResponsabilidade.AddRange(operacoes);
        }
        ViewBag.Cargo = cargoFuncionario;
        ViewBag.Titulo = "Operações sob responsabilidade";
        ViewBag.Descricao = $"Operações em andamento de funcionários no cargo {cargoFuncionario.ToString().Replace("_", " ")}.";
        return View("Operacoes", operacoesSobResponsabilidade);
    }

    public async Task<IActionResult> ConsultarHistoricoOperacoesPorCargo(string? cargo)
    {
        if (!Enum.TryParse(cargo, true, out CargoFuncionario cargoFuncionario) || !Enum.IsDefined(cargoFuncionario))
        {
            return BadRequest("O cargo informado não é válido.");
        }

        var funcionarios = await _funcionarioService.ConsultarFuncionariosPorCargoAsync(cargoFuncionario);
        var historicoOperacoes = new List<OperacaoPortuaria>();
        foreach (var funcionario in funcionarios)
        {
            var operacoes = await _funcionarioService.ConsultarHistoricoOperacoesPorFuncionarioAsync(funcionario.CPF);
            historicoOperacoes.AddRange(operacoes);
        }
        ViewBag.Cargo = cargoFuncionario;
        ViewBag.Titulo = "Histórico de operações";
        ViewBag.Descricao = $"Operações concluídas de funcionários no cargo {cargoFuncionario.ToString().Replace("_", " ")}.";
        return View("Operacoes", historicoOperacoes);
    }


}
