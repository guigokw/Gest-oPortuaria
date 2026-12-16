using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IAtracacaoRepositorio
    {
        Task<List<Atracacao>> ListarTodasAsync();
        Task<Atracacao?> ObterPorIdAsync(int idAtracacao);

        // Consultas específicas do requisito 2.3
        Task<List<Atracacao>> ListarAtracoesAtuaisAsync();
        Task<List<Atracacao>> ListarProgramacaoFuturaAsync();
        Task<List<Atracacao>> ListarHistoricoAsync();

        Task<Berco?> ObterBercoPorIdAsync(int idBerco);
        Task<Embarcacao?> ObterEmbarcacaoPorImoAsync(string imo);

        // Validações de conflito de agendamento e ocupação física
        Task<bool> ExisteConflitoHorarioBercoAsync(int idBerco, DateTimeOffset inicio, DateTimeOffset fim, int? ignorarAtracacaoId = null);
        Task<bool> ExisteConflitoHorarioEmbarcacaoAsync(string imoEmbarcacao, DateTimeOffset inicio, DateTimeOffset fim, int? ignorarAtracacaoId = null);
        Task<bool> PossuiOperacoesNaoFinalizadasAsync(int idAtracacao);
        Task<bool> ExisteAsync(int idAtracacao);

        Task AdicionarAsync(Atracacao atracacao);
        Task AtualizarAsync(Atracacao atracacao);
        Task SalvarAlteracoesAsync();
    }
}
