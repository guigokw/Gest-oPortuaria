using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class EmbarcacaoRepository : IEmbarcacaoRepository
    {

        private readonly PortoDbContext _context;

        public EmbarcacaoRepository(PortoDbContext context)
        {
            _context = context;
        }
        public async Task AdicionarAsync(Embarcacao embarcacao)
        {
            _context.Add(embarcacao);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtracacaoExiste(string numeroIMO)
        {
             return await _context.Atracacao
            .AnyAsync(a => a.ImoEmbarcacao.Contains(numeroIMO));
        }

        public async Task AtualizarAsync(Embarcacao embarcacao)
        {
            _context.Update(embarcacao);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Atracacao>> BuscarHistoricoAtracacao(string numeroIMO)
        {
             return await _context.Atracacao
            .Where(a => a.ImoEmbarcacao.Contains(numeroIMO))
            .ToListAsync();

        }

        public async Task<Embarcacao?> BuscarPeloImo(string numeroIMO)
        {
            return await _context.Embarcacao
            .FirstOrDefaultAsync(m => m.numeroIMO.Contains(numeroIMO));

            
        }

        public async Task<List<Embarcacao>> BuscarPorNome(string nome)
        {
            return await _context.Embarcacao
                .Where(a => a.NomeEmbarcacao.Contains(nome))
                .ToListAsync();
        }

        public async Task<bool> EmbarcacaoExiste(string numeroIMO)
        {
            return await _context.Embarcacao.AnyAsync(e => e.numeroIMO.Contains(numeroIMO));
        }

        public async Task<List<Embarcacao>> Index()
        {
            return await _context.Embarcacao.ToListAsync();
        }

        public async Task RemoverAsync(Embarcacao embarcacao)
        {
            _context.Embarcacao.Remove(embarcacao);
            await _context.SaveChangesAsync();
        }

        public async Task SalvarAlteracoes()
        {
            await _context.SaveChangesAsync();
        }

    }
}
