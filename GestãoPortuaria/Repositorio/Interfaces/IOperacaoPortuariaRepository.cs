using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IOperacaoPortuariaRepository
    {
        Task <List<OperacaoPortuaria>> Index();
        Task AdicionarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria);

        Task<bool> AtualizarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria);

        Task RemoverOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria);

        Task<bool> OperacaoPortuariaExisteAsync(int id);

        Task<bool> FuncionarioExisteAsync(string cpf);

        Task<bool> CargaExisteAsync(int id);

        Task<bool> EmbarcacaoExisteAsync(string numeroIMO);

        Task<OperacaoPortuaria?> BuscarPelaIdAsync(int id);

        Task<List<OperacaoPortuaria>> AcompanharOperacoesEmAndamento();

        Task<List<OperacaoPortuaria>> ConsultarHistorico();

        Task<List<OperacaoPortuaria>> ConsultarProdutividade(DateTimeOffset dataInicio, DateTimeOffset dataFim);

        Task SaveChangesAsync();

        Task<Embarcacao?> BuscarEmbarcacaoPeloImo(string numeroIMO);
        Task<Carga?> BuscarCargaPelaIdAsync(int id);
        Task<Atracacao?> BuscarAtracacaoPelaIdAsync(int id);

        Task<Funcionario?> BuscarFuncionarioPeloCpfAsync(string cpf);


    }
}
