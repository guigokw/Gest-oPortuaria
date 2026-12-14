using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace GestãoPortuaria.Security;

[HtmlTargetElement("a", Attributes = "asp-action")]
[HtmlTargetElement("form", Attributes = "asp-action")]
public sealed class ControleDeAcessoTagHelper : TagHelper
{
    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var area = context.AllAttributes["asp-area"]?.Value?.ToString();
        if (!string.IsNullOrEmpty(area)) return;

        var controller = context.AllAttributes["asp-controller"]?.Value?.ToString()
            ?? ViewContext.RouteData.Values["controller"]?.ToString();
        var action = context.AllAttributes["asp-action"]?.Value?.ToString();
        if (controller != null && action != null && !ControleDeAcesso.Permitido(ViewContext.HttpContext.User, controller, action))
        {
            output.SuppressOutput();
        }
    }
}

[HtmlTargetElement(Attributes = "acesso-controller")]
public sealed class ModuloPermitidoTagHelper : TagHelper
{
    [HtmlAttributeName("acesso-controller")]
    public string Controller { get; set; } = default!;

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (!ControleDeAcesso.Permitido(ViewContext.HttpContext.User, Controller, "Index"))
            output.SuppressOutput();
    }
}
