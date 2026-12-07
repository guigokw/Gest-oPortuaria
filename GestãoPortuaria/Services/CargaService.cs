using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class CargaService
    {
        private readonly ICargaRepository _cargaRepository;

        public CargaService(ICargaRepository cargaRepository)
        {
            _cargaRepository = cargaRepository;
        }

        public Task<List<Carga>> ConsultarCargasAsync(TipoCarga? tipoCarga = null, SituacaoCarga? situacaoCarga = null, bool apenasComHistorico = false)
        {
            return _cargaRepository.ConsultarCargasAsync(tipoCarga, situacaoCarga, apenasComHistorico);
        }

        public Task<Carga?> BuscarPelaIdAsync(int id)
        {
            return _cargaRepository.BuscarPelaIdAsync(id);
        }

        public Task AdicionarCargaAsync(Carga carga)
        {
            return _cargaRepository.AdicionarCargaAsync(carga);
        }

        public Task<bool> AtualizarCargaAsync(Carga carga)
        {
            return _cargaRepository.AtualizarCargaAsync(carga);
        }

        public async Task<bool> RemoverCargaAsync(int idCarga)
        {
            var carga = await _cargaRepository.BuscarPelaIdAsync(idCarga);
            if (carga == null)
            {
                return false;
            }

            if (await _cargaRepository.OperacaoPortuariaExisteAsync(idCarga))
            {
                throw new InvalidOperationException("Não é possível remover uma carga associada a uma operação portuária.");
            }

            await _cargaRepository.RemoverCargaAsync(carga);
            return true;
        }
    }
}
