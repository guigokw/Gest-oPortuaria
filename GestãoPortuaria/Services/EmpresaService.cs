using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class EmpresaService
    {
        private readonly IEmpresaRepository _empresaRepository;

        public EmpresaService(IEmpresaRepository empresaRepository)
        {
            _empresaRepository = empresaRepository;
        }

        public async Task<List<Empresa>> IndexAsync()
        {
            return await _empresaRepository.IndexAsync();
        }

        public async Task AdicionarEmpresaAsync(Empresa empresa)
        {
            await _empresaRepository.AdicionarEmpresaAsync(empresa);
        }

        public async Task<(bool sucesso, string erro)> AtualizarEmpresaAsync(Empresa empresa)
        {
            var empresaExistente = await _empresaRepository.BuscarPeloCnpj(empresa.CNPJ);
            if (empresaExistente == null)
            {
                return (false, "Empresa não encontrada.");
            }

            if (empresa.SituacaoCadastral != SituacaoCadastralEmpresa.Ativa &&
                empresaExistente.SituacaoCadastral == SituacaoCadastralEmpresa.Ativa)
            {
                var erro = await VerificarRelacionamentosAsync(empresa.CNPJ);
                if (erro != null) return (false, erro);
            }

            return await _empresaRepository.AtualizarEmpresaAsync(empresa)
                ? (true, string.Empty)
                : (false, "Empresa não encontrada.");
        }

        public async Task<bool> EmpresaExisteAsync(string cnpj)
        {
            return await _empresaRepository.EmpresaExisteAsync(cnpj);
        }

        public async Task<Empresa?> BuscarPeloCnpj(string cnpj)
        {
            return await _empresaRepository.BuscarPeloCnpj(cnpj);
        }

        public async Task<List<Empresa>> ConsultarEmpresasPorTipo(TipoEmpresa tipoEmpresa)
        {
            return await _empresaRepository.ConsultarEmpresasPorTipo(tipoEmpresa);
        }

        public async Task<List<Empresa>> ConsultarEmpresasPorSituacao(SituacaoCadastralEmpresa situacaoCadastral)
        {
            return await _empresaRepository.ConsultarEmpresasPorSituacao(situacaoCadastral);
        }

        public async Task<bool> CargaExisteAsync(int id)
        {
            return await _empresaRepository.CargaExisteAsync(id);
        }

        public async Task<Carga?> BuscarCargaAsync(int id)
        {
            return await _empresaRepository.BuscarCargaAsync(id);
        }

        public async Task<List<Carga>> ConsultarCargasPorEmpresa(string cnpj)
        {
            return await _empresaRepository.ConsultarCargasPorEmpresa(cnpj);
        }

        public async Task<bool> OperacaoPortuariaExisteAsync(int id)
        {
            return await _empresaRepository.OperacaoPortuariaExisteAsync(id);
        }

        public async Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id)
        {
            return await _empresaRepository.BuscarOperacaoPortuariaAsync(id);
        }

        public async Task<List<OperacaoPortuaria>> ConsultarOperacoesRelacionadas(string cnpj)
        {
            return await _empresaRepository.ConsultarOperacoesRelacionadas(cnpj);
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _empresaRepository.SalvarAlteracoesAsync();
        }

        public async Task<(bool sucesso, string erro)> InativarEmpresa(string cnpj)
        { 
            var empresa = await _empresaRepository.BuscarPeloCnpj(cnpj);

            if (empresa == null)
            {
                return (false, "Empresa não encontrada.");
            }

            if (empresa.SituacaoCadastral == SituacaoCadastralEmpresa.Inapta)
            {
                return (false, "A empresa já está inativa.");
            }

            var erro = await VerificarRelacionamentosAsync(cnpj);
            if (erro != null) return (false, erro);

            empresa.SituacaoCadastral = SituacaoCadastralEmpresa.Inapta;
            await _empresaRepository.SalvarAlteracoesAsync();
            return (true, string.Empty);
        }

        private async Task<string?> VerificarRelacionamentosAsync(string cnpj)
        {
            var operacoes = await _empresaRepository.ConsultarOperacoesRelacionadas(cnpj);
            if (operacoes.Any(operacao =>
                operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.AguardandoInicio ||
                operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento ||
                operacao.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Paralisada))
                return "A empresa possui operações portuárias em aberto e não pode ser inativada.";

            var cargas = await _empresaRepository.ConsultarCargasPorEmpresa(cnpj);
            if (cargas.Any(carga => carga.situacaoCarga != SituacaoCarga.Cancelada && carga.situacaoCarga != SituacaoCarga.Concluida))
                return "A empresa possui cargas que ainda não foram concluídas ou canceladas.";

            return null;
        }

    }
}
