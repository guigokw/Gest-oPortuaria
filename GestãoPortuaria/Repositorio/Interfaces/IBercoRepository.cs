using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IBercoRepositorio
    {
        Task<List<Berco>> ListarTodosAsync();
        Task<Berco?> ObterPorIdAsync(int idBerco);
        Task<List<Atracacao>> ObterHistoricoAtracacoesAsync(int idBerco);

        Task<bool> ExisteAsync(int idBerco);
        Task<bool> NomeJaExisteAsync(string nomeBerco, int? ignorarBercoId = null);
        Task<bool> PossuiAtracacoesVinculadasAsync(int idBerco);
        Task<bool> PossuiAtracacoesNaoFinalizadasAsync(int idBerco);

        Task AdicionarAsync(Berco berco);
        Task AtualizarAsync(Berco berco);
    }
}
