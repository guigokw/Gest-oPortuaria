using GestãoPortuaria.Data;
using GestãoPortuaria.Repositorio.Implementacoes;
using GestãoPortuaria.Repositorio.Interfaces;
using GestãoPortuaria.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("PortoDbContext") ?? throw new InvalidOperationException("Connection string 'PortoDbContext' not found.");

builder.Services.AddDbContext<PortoDbContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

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
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
