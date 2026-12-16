using GestãoPortuaria.Models;
using GestãoPortuaria.Validations.SeuProjetoMvc.Validations;
using Microsoft.AspNetCore.Mvc;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IEmbarcacaoRepository
    {

        Task<List<Embarcacao>> Index();
        Task<Embarcacao?> BuscarPeloImo(string numeroIMO);

        Task AdicionarAsync(Embarcacao embarcacao);

        Task AtualizarAsync(Embarcacao embarcacao);

        Task SalvarAlteracoes();

        Task<bool> AtracacaoExiste(string numeroIMO);

        Task<bool> PossuiAtracacoesNaoFinalizadasAsync(string numeroIMO);

        Task<bool> EmbarcacaoExiste(string numeroIMO);

        Task<List<Atracacao>> BuscarHistoricoAtracacao(string numeroIMO);

        Task<List<Embarcacao>> BuscarPorNome(string nome);
    }
}
