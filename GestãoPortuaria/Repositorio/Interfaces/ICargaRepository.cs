using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface ICargaRepository
    {
        Task<List<Carga>> ConsultarCargasAsync(TipoCarga? tipoCarga, SituacaoCarga? situacaoCarga, bool apenasComHistorico);

        Task<Carga?> BuscarPelaIdAsync(int id);

        Task AdicionarCargaAsync(Carga carga);

        Task<bool> AtualizarCargaAsync(Carga carga);

        Task<bool> CargaExisteAsync(int id);

        Task<bool> OperacaoPortuariaExisteAsync(int idCarga);
        Task<bool> PossuiOperacoesNaoFinalizadasAsync(int idCarga);
    }
}
