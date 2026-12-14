using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestãoPortuaria.Security;

public static class ControleDeAcesso
{
    private static readonly Dictionary<string, HashSet<string>> Consultas = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Atracacaos"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "ConsultarAtracoesAtuais", "ConsultarProgramacaoFutura", "ConsultarHistorico" },
        ["OperacaoPortuarias"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "ConsultarHistorico", "AcompanharOperacoesEmAndamento", "ConsultarProdutividade" },
        ["Cargas"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details" },
        ["Bercoes"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "ConsultarHistoricoUtilizacao" },
        ["Embarcacaos"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "BuscarHistoricoAtracacoes", "BuscarPorNome" },
        ["Empresas"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "ConsultarEmpresasPorTipo", "ConsultarEmpresasPorSituacao", "ConsultarOperacoesRelacionadas", "ConsultarCargasPorEmpresa", "PesquisarPorCnpj" },
        ["Funcionarios"] = new(StringComparer.OrdinalIgnoreCase) { "Index", "Details", "HistoricoOperacoes", "OperacoesSobResponsabilidade", "ConsultarPorCargo", "ConsultarOperacoesSobResponsabilidade", "ConsultarHistoricoOperacoesPorCargo" }
    };

    public static bool Permitido(ClaimsPrincipal usuario, string controller, string action)
    {
        if (controller.Equals("Home", StringComparison.OrdinalIgnoreCase)) return true;
        if (usuario.Identity?.IsAuthenticated != true) return false;
        if (usuario.IsInRole("Administrador")) return true;
        if (usuario.IsInRole("Operador") && (controller.Equals("Atracacaos", StringComparison.OrdinalIgnoreCase) || controller.Equals("OperacaoPortuarias", StringComparison.OrdinalIgnoreCase))) return true;
        return usuario.IsInRole("Consulta") && Consultas.TryGetValue(controller, out var acoes) && acoes.Contains(action);
    }
}

public sealed class ControleDeAcessoFilter : IAsyncAuthorizationFilter
{
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor is ControllerActionDescriptor action &&
            !ControleDeAcesso.Permitido(context.HttpContext.User, action.ControllerName, action.ActionName))
        {
            context.Result = context.HttpContext.User.Identity?.IsAuthenticated == true ? new ForbidResult() : new ChallengeResult();
        }
        return Task.CompletedTask;
    }
}
