using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly PortoDbContext _context;

        public EmpresaRepository(PortoDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarEmpresaAsync(Empresa empresa)
        {
            await _context.Empresa.AddAsync(empresa);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtualizarEmpresaAsync(Empresa empresa)
        {
            var empresaExistente = await _context.Empresa.FindAsync(empresa.CNPJ);
            if (empresaExistente == null)
            {
                return false;
            }

            _context.Entry(empresaExistente).CurrentValues.SetValues(empresa);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Carga?> BuscarCargaAsync(int id)
        {
            return await _context.Carga.FindAsync(id).AsTask();
        }

        public async Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id)
        {
            return await _context.OperacaoPortuaria.FindAsync(id).AsTask();
        }

        public async Task<Empresa?> BuscarPeloCnpj(string cnpj)
        {
            return await _context.Empresa.FindAsync(cnpj).AsTask();
        }

        public async Task<bool> CargaExisteAsync(int id)
        {
            return await _context.Carga.AnyAsync(c => c.idCarga == id);
        }

        public async Task<List<Carga>> ConsultarCargasPorEmpresa(string cnpj)
        {
            return await _context.Carga.Where(c => c.cnpjEmpresa == cnpj).ToListAsync();
        }

        public async Task<List<Empresa>> ConsultarEmpresasPorSituacao(SituacaoCadastralEmpresa situacaoCadastral)
        {
            return await _context.Empresa.Where(e => e.SituacaoCadastral == situacaoCadastral).ToListAsync();
        }

        public async Task<List<Empresa>> ConsultarEmpresasPorTipo(TipoEmpresa tipoEmpresa)
        { 
            return await _context.Empresa.Where(e => e.TipoEmpresa == tipoEmpresa).ToListAsync();
        }

        public async Task<List<OperacaoPortuaria>> ConsultarOperacoesRelacionadas(string cnpj)
        {
            return await (
                from operacao in _context.OperacaoPortuaria.AsNoTracking()
                join carga in _context.Carga.AsNoTracking()
                    on operacao.idCarga equals carga.idCarga
                where carga.cnpjEmpresa == cnpj
                select operacao
            ).ToListAsync();
        }

        public async Task<bool> EmpresaExisteAsync(string cnpj)
        {
            return await _context.Empresa.AnyAsync(e => e.CNPJ == cnpj);
        }

        public async Task<List<Empresa>> IndexAsync()
        {
            return await _context.Empresa.ToListAsync();    
        }

        public async Task<bool> OperacaoPortuariaExisteAsync(int id)
        {
            return await _context.OperacaoPortuaria.AnyAsync(o => o.idOperacaoPortuaria == id);
        }

        public async Task RemoverEmpresaAsync(Empresa empresa)
        {
            _context.Empresa.Remove(empresa);
            await _context.SaveChangesAsync();
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
