using System.ComponentModel.DataAnnotations;
using GestãoPortuaria.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace GestãoPortuaria.Areas.Identity.Pages.Account;

[AllowAnonymous]
[EnableRateLimiting("cadastro-publico")]
public class CadastroModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly PortoDbContext _db;
    private readonly ILogger<CadastroModel> _logger;

    public CadastroModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
        PortoDbContext db, ILogger<CadastroModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        [StringLength(100, MinimumLength = 12, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme a senha.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar senha")]
        [Compare(nameof(Password), ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public IActionResult OnGet(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
        return _signInManager.IsSignedIn(User) ? LocalRedirect(ReturnUrl!) : Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
        if (_signInManager.IsSignedIn(User)) return LocalRedirect(ReturnUrl!);
        if (!ModelState.IsValid) return Page();

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email };
        var result = await _userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        result = await _userManager.AddToRoleAsync(user, "Consulta");
        if (!result.Succeeded)
        {
            _logger.LogError("Não foi possível atribuir o perfil de consulta: {Errors}",
                string.Join("; ", result.Errors.Select(error => error.Description)));
            ModelState.AddModelError(string.Empty, "Não foi possível concluir o cadastro. Tente novamente ou procure o administrador.");
            return Page();
        }

        await transaction.CommitAsync();
        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("Uma conta de consulta foi criada por cadastro público.");
        return LocalRedirect(ReturnUrl!);
    }
}
