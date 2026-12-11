using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class FuncionarioService
    {

        private readonly IFuncionarioRepository _funcionarioRepository;

        public FuncionarioService(IFuncionarioRepository funcionarioRepository)
        {
            _funcionarioRepository = funcionarioRepository;
        }

        public async Task<List<Funcionario>> ListarFuncionariosAsync()
        {
            return await _funcionarioRepository.IndexAsync();
        }

        public async Task<Funcionario?> BuscarFuncionarioPeloCpfAsync(string cpf)
        {
            return await _funcionarioRepository.BuscarPeloCpf(cpf);
        }

        public async Task<bool> AdicionarFuncionarioAsync(Funcionario funcionario)
        {
            var funcionarioExistente = await BuscarFuncionarioPeloCpfAsync(funcionario.CPF);
            if (funcionarioExistente != null)
            {
                return false;
            }

            await _funcionarioRepository.AdicionarFuncionarioAsync(funcionario);
            return true;
        }



        public async Task<bool> RemoverFuncionarioAsync(string cpf)
        {
            var funcionarioExistente = await BuscarFuncionarioPeloCpfAsync(cpf);
            if (funcionarioExistente == null)
            {
                return false;
            }
            var operacaoRelacionada = await OperacaoPortuariaRelacionadaFuncionarioAsync(cpf);
            if (operacaoRelacionada)
            {
                return false;
            }
            await _funcionarioRepository.RemoverFuncionarioAsync(funcionarioExistente);
            return true;
        }

        public async Task<(bool sucesso, string mensagem)> AtualizarFuncionarioAsync(Funcionario funcionario)
        {
            var funcionarioExistente = await BuscarFuncionarioPeloCpfAsync(funcionario.CPF);
            if (funcionarioExistente == null)
            {
                return (false, "Funcionário não encontrado.");
            }

            funcionarioExistente.NomeFuncionario = funcionario.NomeFuncionario;
            funcionarioExistente.EmailFuncionario = funcionario.EmailFuncionario;
            funcionarioExistente.CargoFuncionario = funcionario.CargoFuncionario;
            funcionarioExistente.dataContratacao = funcionario.dataContratacao;
            funcionarioExistente.SituacaoFuncionario = funcionario.SituacaoFuncionario;

            var sucesso = await _funcionarioRepository.AtualizarFuncionarioAsync(funcionarioExistente);
            return sucesso
                ? (true, "Funcionário atualizado com sucesso.")
                : (false, "Falha ao atualizar o funcionário.");
        }

        public Task<List<Funcionario>> ConsultarFuncionariosPorCargoAsync(CargoFuncionario cargo)
        {
            return _funcionarioRepository.ConsultarFuncionariosPorCargo(cargo);
        }

        public async Task<List<OperacaoPortuaria>> ConsultarHistoricoOperacoesPorFuncionarioAsync(string cpf)
        {
            List<OperacaoPortuaria> operacoes = await _funcionarioRepository.ConsultarHistoricoOperacoesPorFuncionario(cpf);
            if (operacoes == null || operacoes.Count == 0)
            {
                return new List<OperacaoPortuaria>();
            }
            return operacoes;
        }

        public async Task<List<OperacaoPortuaria>> ConsultarOperacoesSobResponsabilidadeAsync(string cpf)
        {
            List<OperacaoPortuaria> operacoes = await _funcionarioRepository.ConsultarOperacoesSobResponsabilidade(cpf);
            if (operacoes == null || operacoes.Count == 0)
            {
                return new List<OperacaoPortuaria>();
            }
            return operacoes;
        }

        public async Task<bool> OperacaoPortuariaExisteAsync(int id)
        {
            return await _funcionarioRepository.OperacaoPortuariaExiste(id);
        }

        public async Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id)
        {
            return await _funcionarioRepository.BuscarOperacaoPortuariaAsync(id);
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _funcionarioRepository.SalvarAlteracoesAsync();
        }

        public async Task<bool> FuncionarioExisteAsync(string cpf)
        {
            return await _funcionarioRepository.FuncionarioExisteAsync(cpf);
        }

        public async Task<bool> OperacaoPortuariaRelacionadaFuncionarioAsync(string cpf)
        {
            return await _funcionarioRepository.OperacaoPortuariaRelacionadaFuncionario(cpf);
        }

        public async Task<Funcionario> InativarFuncionario(string cpf)
        {
            var funcionario = await BuscarFuncionarioPeloCpfAsync(cpf);
            if (funcionario != null)
            {
                funcionario.SituacaoFuncionario = SituacaoFuncionario.Inativo;
                await _funcionarioRepository.AtualizarFuncionarioAsync(funcionario);
            }
            return funcionario;
        }

    }
}
