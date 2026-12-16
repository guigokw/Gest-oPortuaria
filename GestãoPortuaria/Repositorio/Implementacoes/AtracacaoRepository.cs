using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class AtracacaoRepositorio : IAtracacaoRepositorio
    {
        private readonly PortoDbContext _context;

        public AtracacaoRepositorio(PortoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Atracacao>> ListarTodasAsync()
        {
            return await _context.Atracacao
                .OrderByDescending(a => a.dataAtracacaoPrevistoChegada)
                .ToListAsync();
        }

        public async Task<Atracacao?> ObterPorIdAsync(int idAtracacao)
        {
            return await _context.Atracacao
                .FirstOrDefaultAsync(m => m.idAtracacao == idAtracacao);
        }

        // Consultar atracações atuais (navios no berço no momento)
        public async Task<List<Atracacao>> ListarAtracoesAtuaisAsync()
        {
            return await _context.Atracacao
                .Where(a => a.situacaoAtracacao == SituacaoAtracacao.atracado)
                .OrderBy(a => a.dataAtracacaoReaisChegada)
                .ToListAsync();
        }

        // Consultar programação futura (agendamentos previstos)
        public async Task<List<Atracacao>> ListarProgramacaoFuturaAsync()
        {
            return await _context.Atracacao
                .Where(a => a.situacaoAtracacao == SituacaoAtracacao.previsto)
                .OrderBy(a => a.dataAtracacaoPrevistoChegada)
                .ToListAsync();
        }

        // Consultar histórico (atracações já concluídas)
        public async Task<List<Atracacao>> ListarHistoricoAsync()
        {
            return await _context.Atracacao
                .Where(a => a.situacaoAtracacao == SituacaoAtracacao.operacao_concluida || a.situacaoAtracacao == SituacaoAtracacao.cancelado)
                .OrderByDescending(a => a.dataAtracacaoReaisSaida ?? a.dataAtracacaoPrevistoChegada)
                .ToListAsync();
        }

        public async Task<Berco?> ObterBercoPorIdAsync(int idBerco)
        {
            return await _context.Berco
                .FirstOrDefaultAsync(b => b.IdBerco == idBerco);
        }

        public async Task<Embarcacao?> ObterEmbarcacaoPorImoAsync(string imo)
        {
            return await _context.Embarcacao
                .FirstOrDefaultAsync(e => e.numeroIMO == imo);
        }

        // Permite agendar várias atracações futuras no mesmo berço, desde que não haja choque de horário
        public async Task<bool> ExisteConflitoHorarioBercoAsync(int idBerco, DateTimeOffset inicio, DateTimeOffset fim, int? ignorarAtracacaoId = null)
        {
            return await _context.Atracacao.AnyAsync(a =>
                a.idBerco == idBerco &&
                a.idAtracacao != ignorarAtracacaoId &&
                a.situacaoAtracacao != null &&
                a.situacaoAtracacao != SituacaoAtracacao.operacao_concluida &&
                a.situacaoAtracacao != SituacaoAtracacao.cancelado &&
                inicio < (a.dataAtracacaoReaisSaida ?? a.dataAtracacaoPrevistoSaida) &&
                fim > (a.dataAtracacaoReaisChegada ?? a.dataAtracacaoPrevistoChegada));
        }

        // Impede agendar a mesma embarcação em dois lugares no mesmo horário
        public async Task<bool> ExisteConflitoHorarioEmbarcacaoAsync(string imoEmbarcacao, DateTimeOffset inicio, DateTimeOffset fim, int? ignorarAtracacaoId = null)
        {
            return await _context.Atracacao.AnyAsync(a =>
                a.ImoEmbarcacao == imoEmbarcacao &&
                a.idAtracacao != ignorarAtracacaoId &&
                a.situacaoAtracacao != null &&
                a.situacaoAtracacao != SituacaoAtracacao.operacao_concluida &&
                a.situacaoAtracacao != SituacaoAtracacao.cancelado &&
                inicio < (a.dataAtracacaoReaisSaida ?? a.dataAtracacaoPrevistoSaida) &&
                fim > (a.dataAtracacaoReaisChegada ?? a.dataAtracacaoPrevistoChegada));
        }

        public async Task<bool> PossuiOperacoesNaoFinalizadasAsync(int idAtracacao)
        {
            return await _context.OperacaoPortuaria.AnyAsync(operacao =>
                operacao.idAtracacao == idAtracacao &&
                (operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.AguardandoInicio ||
                 operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento ||
                 operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Paralisada));
        }

        public async Task<bool> ExisteAsync(int idAtracacao)
        {
            return await _context.Atracacao
                .AnyAsync(e => e.idAtracacao == idAtracacao);
        }

        public async Task AdicionarAsync(Atracacao atracacao)
        {
            await _context.Atracacao.AddAsync(atracacao);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Atracacao atracacao)
        {
            _context.Atracacao.Update(atracacao);
            await _context.SaveChangesAsync();
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
