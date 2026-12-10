using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;

namespace GestãoPortuaria.Repositorio.Interfaces
{
    public interface IEmpresaRepository
    {
        Task<List<Empresa>> IndexAsync();
        Task AdicionarEmpresaAsync(Empresa empresa);

        Task<bool> AtualizarEmpresaAsync(Empresa empresa);

        Task RemoverEmpresaAsync(Empresa empresa);

        Task SalvarAlteracoesAsync();

        Task<bool> EmpresaExisteAsync(string cnpj);

        Task<Empresa?> BuscarPeloCnpj(string cnpj);

        Task<List<Empresa>> ConsultarEmpresasPorTipo(TipoEmpresa tipoEmpresa);

        Task<List<Empresa>> ConsultarEmpresasPorSituacao(SituacaoCadastralEmpresa situacaoCadastral);

        Task<bool> CargaExisteAsync(int id);

        Task<Carga?> BuscarCargaAsync(int id);

        Task<List<Carga>> ConsultarCargasPorEmpresa(string cnpj);

        Task<bool> OperacaoPortuariaExisteAsync(int id);

        Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id);

        Task<List<OperacaoPortuaria>> ConsultarOperacoesRelacionadas(string cnpj);




    }
}
