using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class BercoRepositorio : IBercoRepositorio
    {
        private readonly PortoDbContext _context;

        public BercoRepositorio(PortoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Berco>> ListarTodosAsync()
        {
            return await _context.Berco
                .OrderBy(b => b.nomeBerco)
                .ToListAsync();
        }

        public async Task<Berco?> ObterPorIdAsync(int idBerco)
        {
            return await _context.Berco
                .FirstOrDefaultAsync(m => m.IdBerco == idBerco);
        }

        public async Task<List<Atracacao>> ObterHistoricoAtracacoesAsync(int idBerco)
        {
            return await _context.Atracacao
                .Where(a => a.idBerco == idBerco)
                .OrderByDescending(a => a.dataAtracacaoPrevistoChegada)
                .ToListAsync();
        }

        public async Task<bool> ExisteAsync(int idBerco)
        {
            return await _context.Berco
                .AnyAsync(e => e.IdBerco == idBerco);
        }

        public async Task<bool> NomeJaExisteAsync(string nomeBerco, int? ignorarBercoId = null)
        {
            return await _context.Berco
                .AnyAsync(b => b.nomeBerco.ToLower() == nomeBerco.Trim().ToLower() && b.IdBerco != ignorarBercoId);
        }

        public async Task<bool> PossuiAtracacoesVinculadasAsync(int idBerco)
        {
            return await _context.Atracacao
                .AnyAsync(a => a.idBerco == idBerco);
        }

        public async Task<bool> PossuiAtracacoesNaoFinalizadasAsync(int idBerco)
        {
            return await _context.Atracacao.AnyAsync(a =>
                a.idBerco == idBerco &&
                a.situacaoAtracacao != null &&
                a.situacaoAtracacao != SituacaoAtracacao.operacao_concluida &&
                a.situacaoAtracacao != SituacaoAtracacao.cancelado);
        }

        public async Task AdicionarAsync(Berco berco)
        {
            await _context.Berco.AddAsync(berco);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Berco berco)
        {
            _context.Berco.Update(berco);
            await _context.SaveChangesAsync();
        }
    }
}

