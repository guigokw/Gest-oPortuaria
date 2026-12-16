using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class CargaService
    {
        private readonly ICargaRepository _cargaRepository;
        private readonly IEmpresaRepository _empresaRepository;

        public CargaService(ICargaRepository cargaRepository, IEmpresaRepository empresaRepository)
        {
            _cargaRepository = cargaRepository;
            _empresaRepository = empresaRepository;
        }

        public Task<List<Carga>> ConsultarCargasAsync(TipoCarga? tipoCarga = null, SituacaoCarga? situacaoCarga = null, bool apenasComHistorico = false)
        {
            return _cargaRepository.ConsultarCargasAsync(tipoCarga, situacaoCarga, apenasComHistorico);
        }

        public Task<Carga?> BuscarPelaIdAsync(int id)
        {
            return _cargaRepository.BuscarPelaIdAsync(id);
        }

        public async Task AdicionarCargaAsync(Carga carga)
        {
            await ValidarEmpresaAtivaAsync(carga.cnpjEmpresa);
            carga.situacaoCarga = SituacaoCarga.Manifestada;
            await _cargaRepository.AdicionarCargaAsync(carga);
        }

        public async Task<bool> AtualizarCargaAsync(Carga carga)
        {
            var existente = await _cargaRepository.BuscarPelaIdAsync(carga.idCarga);
            if (existente == null) return false;

            if (existente.cnpjEmpresa != carga.cnpjEmpresa)
                await ValidarEmpresaAtivaAsync(carga.cnpjEmpresa);

            if ((existente.situacaoCarga == SituacaoCarga.Cancelada || existente.situacaoCarga == SituacaoCarga.Concluida) &&
                carga.situacaoCarga != existente.situacaoCarga)
                throw new InvalidOperationException("Uma carga cancelada ou concluída não pode voltar a uma situação anterior.");

            if (carga.situacaoCarga == SituacaoCarga.Cancelada &&
                await _cargaRepository.PossuiOperacoesNaoFinalizadasAsync(carga.idCarga))
                throw new InvalidOperationException("A carga não pode ser cancelada enquanto houver operações portuárias em aberto.");

            return await _cargaRepository.AtualizarCargaAsync(carga);
        }

        public async Task<(bool Sucesso, string Erro)> CancelarCargaAsync(int idCarga)
        {
            var carga = await _cargaRepository.BuscarPelaIdAsync(idCarga);
            if (carga == null) return (false, "Carga não encontrada.");

            if (carga.situacaoCarga == SituacaoCarga.Cancelada || carga.situacaoCarga == SituacaoCarga.Concluida)
                return (false, "A carga já está em uma situação final e não pode ser cancelada.");

            if (await _cargaRepository.PossuiOperacoesNaoFinalizadasAsync(idCarga))
                return (false, "A carga não pode ser cancelada enquanto houver operações portuárias em aberto.");

            carga.situacaoCarga = SituacaoCarga.Cancelada;
            if (!await _cargaRepository.AtualizarCargaAsync(carga))
                return (false, "Não foi possível registrar o cancelamento da carga.");

            return (true, string.Empty);
        }

        private async Task ValidarEmpresaAtivaAsync(string cnpj)
        {
            var empresa = await _empresaRepository.BuscarPeloCnpj(cnpj);
            if (empresa == null)
                throw new InvalidOperationException("A empresa informada não está cadastrada.");

            if (empresa.SituacaoCadastral != SituacaoCadastralEmpresa.Ativa)
                throw new InvalidOperationException("Não é possível cadastrar ou transferir cargas para uma empresa inativa.");
        }
    }
}
