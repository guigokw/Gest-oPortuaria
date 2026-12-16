using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IFuncionarioRepository
    {
        Task<List<Funcionario>> IndexAsync();

        Task AdicionarFuncionarioAsync(Funcionario funcionario);

        Task<bool> AtualizarFuncionarioAsync(Funcionario funcionario);

        Task SalvarAlteracoesAsync();

        Task<bool> FuncionarioExisteAsync(string cpf);

        Task<Funcionario?> BuscarPeloCpf(string cpf);

        Task<List<Funcionario>> ConsultarFuncionariosPorCargo(CargoFuncionario cargo);

        Task<List<OperacaoPortuaria>> ConsultarHistoricoOperacoesPorFuncionario(string cpf);

        Task<List<OperacaoPortuaria>> ConsultarOperacoesSobResponsabilidade(string cpf);

        Task<bool> OperacaoPortuariaExiste(int id);

        Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id);

        Task<bool> OperacaoPortuariaRelacionadaFuncionario(string cpf);
        Task<bool> PossuiOperacoesNaoFinalizadasAsync(string cpf);

    }
}
