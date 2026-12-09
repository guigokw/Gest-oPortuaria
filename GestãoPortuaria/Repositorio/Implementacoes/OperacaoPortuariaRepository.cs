using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class OperacaoPortuariaRepository : IOperacaoPortuariaRepository
    {

        private readonly PortoDbContext _context;

        public OperacaoPortuariaRepository(PortoDbContext context)
        {
            _context = context;
        }
        public async Task<List<OperacaoPortuaria>> AcompanharOperacoesEmAndamento()
        {
            return await _context.OperacaoPortuaria
                .Where(o => o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento)
                .ToListAsync();
        }

        public async Task AdicionarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {
            await _context.OperacaoPortuaria.AddAsync(operacaoPortuaria);
            await _context.SaveChangesAsync();
        }
        

        public async Task<bool> AtualizarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {
            _context.OperacaoPortuaria.Update(operacaoPortuaria);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OperacaoPortuaria?> BuscarPelaIdAsync(int id)
        {
            return await _context.OperacaoPortuaria.FindAsync(id);
        }

        public async Task<bool> CargaExisteAsync(int id)
        {
            return await _context.Carga.AnyAsync(c => c.idCarga == id);
        }

        public async Task<List<OperacaoPortuaria>> ConsultarHistorico()
        {
            return await _context.OperacaoPortuaria.
                Where(o => o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Concluida).
                ToListAsync();
        }
        

        public async Task<List<OperacaoPortuaria>> ConsultarProdutividade(DateTimeOffset dataInicio, DateTimeOffset dataFim)
        {
            return await _context.OperacaoPortuaria
                .Where(o => o.dataHoraInicioOperacao >= dataInicio && o.dataHoraFimOperacao <= dataFim)
                .ToListAsync(); 
        }

        public async Task<bool> EmbarcacaoExisteAsync(string numeroIMO)
        {
            return await _context.Embarcacao.AnyAsync(e => e.numeroIMO == numeroIMO);
        }

        public async Task<bool> FuncionarioExisteAsync(string cpf)
        {
            return await _context.Funcionario.AnyAsync(f => f.CPF == cpf);
        }

        public async Task<List<OperacaoPortuaria>> Index()
        {
            return await _context.OperacaoPortuaria.ToListAsync();
        }

  

        public async Task<bool> OperacaoPortuariaExisteAsync(int id)
        {
            return await _context.OperacaoPortuaria.AnyAsync(o => o.idOperacaoPortuaria == id);
        }

        public async Task RemoverOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {
            _context.OperacaoPortuaria.Remove(operacaoPortuaria);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Embarcacao?> BuscarEmbarcacaoPeloImo(string numeroIMO)
        {
            return await _context.Embarcacao.FirstOrDefaultAsync(e => e.numeroIMO == numeroIMO);
        }

        public async Task<Carga?> BuscarCargaPelaIdAsync(int id)
        {
            return await _context.Carga.FirstOrDefaultAsync(c => c.idCarga == id);
        }

        public async Task<Atracacao?> BuscarAtracacaoPelaIdAsync(int id)
        {
            return await _context.Atracacao.FirstOrDefaultAsync(a => a.idAtracacao == id);
        }

        public async Task<Funcionario?> BuscarFuncionarioPeloCpfAsync(string cpf)
        {
            return await _context.Funcionario.FirstOrDefaultAsync(f => f.CPF == cpf);
        }
    }
}
