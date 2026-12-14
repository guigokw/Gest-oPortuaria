using GestãoPortuaria.Data;
using GestãoPortuaria.Repositorio.Implementacoes;
using GestãoPortuaria.Repositorio.Interfaces;
using GestãoPortuaria.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GestãoPortuaria.Security;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PortoDbContext")
    ?? throw new InvalidOperationException("Connection string 'PortoDbContext' not found.");

builder.Services.AddDbContext<PortoDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 12;
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<PortoDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(5));
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add<ControleDeAcessoFilter>();
});
builder.Services.AddRazorPages();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("cadastro-publico", context =>
        RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "sem-ip", _ =>
            new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(15), QueueLimit = 0 }));
});

builder.Services.AddScoped<IAtracacaoRepositorio, AtracacaoRepositorio>();
builder.Services.AddScoped<AtracacaoService>();

builder.Services.AddScoped<IBercoRepositorio, BercoRepositorio>();
builder.Services.AddScoped<BercoService>();

builder.Services.AddScoped<IEmbarcacaoRepository, EmbarcacaoRepository>();
builder.Services.AddScoped<EmbarcacaoService>();

builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<EmpresaService>();

builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<FuncionarioService>();

builder.Services.AddScoped<ICargaRepository, CargaRepository>();
builder.Services.AddScoped<CargaService>();

builder.Services.AddScoped<IOperacaoPortuariaRepository, OperacaoPortuariaRepository>();
builder.Services.AddScoped<OperacaoPortuariaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication(); // 3. Obrigatório vir ANTES de UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

await InicializacaoIdentity.ConfigurarAsync(app.Services, app.Configuration);

app.Run();

