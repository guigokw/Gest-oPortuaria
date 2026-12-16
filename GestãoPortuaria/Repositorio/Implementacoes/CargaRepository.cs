using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class CargaRepository : ICargaRepository
    {
        private readonly PortoDbContext _context;

        public CargaRepository(PortoDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarCargaAsync(Carga carga)
        {
            await _context.Carga.AddAsync(carga);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtualizarCargaAsync(Carga carga)
        {
            var cargaExistente = await _context.Carga.FindAsync(carga.idCarga);
            if (cargaExistente == null)
            {
                return false;
            }

            cargaExistente.descricaoCarga = carga.descricaoCarga;
            cargaExistente.tipoCarga = carga.tipoCarga;
            cargaExistente.pesoCarga = carga.pesoCarga;
            cargaExistente.quantidadeCarga = carga.quantidadeCarga;
            cargaExistente.unidadeMedida = carga.unidadeMedida;
            cargaExistente.origemCarga = carga.origemCarga;
            cargaExistente.destinoCarga = carga.destinoCarga;
            cargaExistente.cnpjEmpresa = carga.cnpjEmpresa;
            cargaExistente.situacaoCarga = carga.situacaoCarga;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Carga?> BuscarPelaIdAsync(int id)
        {
            return await _context.Carga.FindAsync(id);
        }

        public async Task<bool> CargaExisteAsync(int id)
        {
            return await _context.Carga.AnyAsync(carga => carga.idCarga == id);
        }

        public async Task<List<Carga>> ConsultarCargasAsync(TipoCarga? tipoCarga, SituacaoCarga? situacaoCarga, bool apenasComHistorico)
        {
            var consulta = _context.Carga.AsNoTracking().AsQueryable();

            if (tipoCarga.HasValue)
            {
                consulta = consulta.Where(carga => carga.tipoCarga == tipoCarga.Value);
            }

            if (situacaoCarga.HasValue)
            {
                consulta = consulta.Where(carga => carga.situacaoCarga == situacaoCarga.Value);
            }

            if (apenasComHistorico)
            {
                consulta = consulta.Where(carga => _context.OperacaoPortuaria.Any(operacao => operacao.idCarga == carga.idCarga));
            }

            return await consulta.OrderBy(carga => carga.idCarga).ToListAsync();
        }

        public async Task<bool> OperacaoPortuariaExisteAsync(int idCarga)
        {
            return await _context.OperacaoPortuaria.AnyAsync(operacao => operacao.idCarga == idCarga);
        }

        public async Task<bool> PossuiOperacoesNaoFinalizadasAsync(int idCarga)
        {
            return await _context.OperacaoPortuaria.AnyAsync(operacao =>
                operacao.idCarga == idCarga &&
                (operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.AguardandoInicio ||
                 operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento ||
                 operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Paralisada));
        }
    }
}
