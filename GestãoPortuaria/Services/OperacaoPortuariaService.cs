using AspNetCoreGeneratedDocument;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class OperacaoPortuariaService
    {
        private readonly IOperacaoPortuariaRepository _operacaoPortuariaRepository;

        public OperacaoPortuariaService(IOperacaoPortuariaRepository operacaoPortuariaRepository)
        {
            _operacaoPortuariaRepository = operacaoPortuariaRepository;
        }

        public async Task<bool> FuncionarioExisteAsync(string cpf)
        {
            var funcionario =  await _operacaoPortuariaRepository.FuncionarioExisteAsync(cpf);

            if (funcionario)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> OperacaoPortuariaExisteAsync(int id)
        {
            var operacaoPortuaria = await _operacaoPortuariaRepository.OperacaoPortuariaExisteAsync(id);
            if (operacaoPortuaria)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> CargaExisteAsync(int id)
        {
            var carga = await _operacaoPortuariaRepository.CargaExisteAsync(id);
            if (carga)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> EmbarcacaoExisteAsync(string numeroIMO)
        {
            var embarcacao = await _operacaoPortuariaRepository.EmbarcacaoExisteAsync(numeroIMO);
            if (embarcacao)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<List<OperacaoPortuaria>> ConsultarHistorico()
        {
            return await _operacaoPortuariaRepository.ConsultarHistorico();
        }

        public async Task<List<OperacaoPortuaria>> ConsultarProdutividade(DateTimeOffset dataInicio, DateTimeOffset dataFim)
        {
            return await _operacaoPortuariaRepository.ConsultarProdutividade(dataInicio, dataFim);
        }

        public async Task<List<OperacaoPortuaria>> Index()
        {
            return await _operacaoPortuariaRepository.Index();
        }

        public async Task AdicionarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {

            var embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);
            var atracacao = await _operacaoPortuariaRepository.BuscarAtracacaoPelaIdAsync(operacaoPortuaria.idAtracacao);
            if (atracacao == null)
            {
                throw new ArgumentException("A atracação especificada não existe.", nameof(operacaoPortuaria.idAtracacao));
            }

            var funcionario = await _operacaoPortuariaRepository.BuscarFuncionarioPeloCpfAsync(operacaoPortuaria.CpfFuncionario);
            if (funcionario == null)
                throw new ArgumentException("O funcionário responsável não existe.", nameof(operacaoPortuaria.CpfFuncionario));

            var carga = await _operacaoPortuariaRepository.BuscarCargaPelaIdAsync(operacaoPortuaria.idCarga);
            if (carga == null)
                throw new ArgumentException("A carga especificada não existe.", nameof(operacaoPortuaria.idCarga));

            if (embarcacao == null)
                throw new ArgumentException("A embarcação especificada não existe.", nameof(operacaoPortuaria.IMOembarcacao));

            if (atracacao.ImoEmbarcacao != embarcacao.numeroIMO)
                throw new InvalidOperationException("A embarcação informada não corresponde à embarcação desta atracação.");

            if (funcionario.SituacaoFuncionario != Enum.SituacaoFuncionario.Ativo)
                throw new InvalidOperationException("Somente funcionários ativos podem ser vinculados a uma nova operação portuária.");

            if (embarcacao.situacaoOperacional == Enum.SituacaoOperacionalEmbarcacao.inativa)
                throw new InvalidOperationException("Uma embarcação inativa não pode ser vinculada a uma operação portuária.");

            if (carga.situacaoCarga == Enum.SituacaoCarga.Cancelada ||
                carga.situacaoCarga == Enum.SituacaoCarga.Concluida ||
                carga.situacaoCarga == Enum.SituacaoCarga.Bloqueada ||
                carga.situacaoCarga == Enum.SituacaoCarga.EmMovimentacao)
                throw new InvalidOperationException("A carga está cancelada, concluída, bloqueada ou já em movimentação e não pode ser vinculada a uma nova operação.");

            if (atracacao.situacaoAtracacao != Enum.SituacaoAtracacao.atracado)
            {
                throw new InvalidOperationException("A atracação não está em andamento e não pode ser associada a uma operação portuária.");
            }

            if (embarcacao.situacaoOperacional == Enum.SituacaoOperacionalEmbarcacao.navegacao)
                throw new InvalidOperationException("Não é possível realizar uma operação portuária com uma embarcação que está em navegação.");

            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.AguardandoInicio;

            await _operacaoPortuariaRepository.AdicionarOperacaoPortuariaAsync(operacaoPortuaria);
        }

        public async Task<bool> AtualizarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {
            var existente = await _operacaoPortuariaRepository.BuscarPelaIdAsync(operacaoPortuaria.idOperacaoPortuaria);
            if (existente == null)
                return false;

            existente.tipoOperacaoPortuaria = operacaoPortuaria.tipoOperacaoPortuaria;
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(existente);
            return true;
        }

        public async Task CancelarOperacaoPortuariaAsync(int idOperacaoPortuaria)
        {
            var operacao = await _operacaoPortuariaRepository.BuscarPelaIdAsync(idOperacaoPortuaria);
            if (operacao == null)
                throw new ArgumentException("A operação portuária especificada não existe.", nameof(idOperacaoPortuaria));

            if (operacao.situacaoOperacaoPortuaria != Enum.SituacaoOperacaoPortuaria.Planejada &&
                operacao.situacaoOperacaoPortuaria != Enum.SituacaoOperacaoPortuaria.AguardandoInicio)
                throw new InvalidOperationException("Somente operações planejadas ou aguardando início podem ser canceladas.");

            operacao.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.Cancelada;
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(operacao);
        }

        public async Task<OperacaoPortuaria?> BuscarPelaIdAsync(int id)
        {
            return await _operacaoPortuariaRepository.BuscarPelaIdAsync(id);
        }

        public async Task<List<OperacaoPortuaria>> AcompanharOperacoesEmAndamento()
        {
            return await _operacaoPortuariaRepository.AcompanharOperacoesEmAndamento();
        }

        public async Task SaveChangesAsync()
        {
            await _operacaoPortuariaRepository.SaveChangesAsync();
        }

        public async Task IniciarOperacoes(int idOperacaoPortuaria, DateTimeOffset dataHoraInicio)
        {
            var operacaoPortuaria = await _operacaoPortuariaRepository.BuscarPelaIdAsync(idOperacaoPortuaria);

            if (operacaoPortuaria == null)
            {
                throw new ArgumentException("A operação portuária especificada não existe.", nameof(idOperacaoPortuaria));
            }

            if (operacaoPortuaria.situacaoOperacaoPortuaria != Enum.SituacaoOperacaoPortuaria.AguardandoInicio)
            {
                throw new InvalidOperationException("A operação portuária não está aguardando início e não pode ser iniciada.");
            }

            var atracacao = await _operacaoPortuariaRepository.BuscarAtracacaoPelaIdAsync(operacaoPortuaria.idAtracacao);
            if (atracacao == null || atracacao.situacaoAtracacao != Enum.SituacaoAtracacao.atracado ||
                atracacao.ImoEmbarcacao != operacaoPortuaria.IMOembarcacao)
                throw new InvalidOperationException("A atracação não está ativa ou não corresponde à embarcação da operação.");

            if (dataHoraInicio < atracacao.dataAtracacaoReaisChegada)
            {
                throw new ArgumentException("A data e hora de início da operação não pode ser anterior à data e hora de início da atracação.", nameof(dataHoraInicio));
            }

            var embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);
            var funcionario = await _operacaoPortuariaRepository.BuscarFuncionarioPeloCpfAsync(operacaoPortuaria.CpfFuncionario);
            var carga = await _operacaoPortuariaRepository.BuscarCargaPelaIdAsync(operacaoPortuaria.idCarga);
            if (embarcacao == null || embarcacao.situacaoOperacional == Enum.SituacaoOperacionalEmbarcacao.inativa)
                throw new InvalidOperationException("A embarcação não está disponível para iniciar a operação.");
            if (funcionario == null || funcionario.SituacaoFuncionario != Enum.SituacaoFuncionario.Ativo)
                throw new InvalidOperationException("O funcionário responsável não está ativo.");
            if (carga == null || carga.situacaoCarga == Enum.SituacaoCarga.Cancelada ||
                carga.situacaoCarga == Enum.SituacaoCarga.Concluida || carga.situacaoCarga == Enum.SituacaoCarga.Bloqueada)
                throw new InvalidOperationException("A carga não está disponível para iniciar a operação.");

            operacaoPortuaria.dataHoraInicioOperacao = dataHoraInicio;
            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.EmAndamento;
            embarcacao.situacaoOperacional = Enum.SituacaoOperacionalEmbarcacao.EmOperacao;
            carga.situacaoCarga = Enum.SituacaoCarga.EmMovimentacao;
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(operacaoPortuaria);
        }

        public async Task FinalizarOperacaoPortuaria(int idOperacaoPortuaria, DateTimeOffset dataHoraFim)
        {
            var operacaoPortuaria = await _operacaoPortuariaRepository.BuscarPelaIdAsync(idOperacaoPortuaria);
            if (operacaoPortuaria == null)
            {
                throw new ArgumentException("A operação portuária especificada não existe.", nameof(idOperacaoPortuaria));
            }

            if (operacaoPortuaria.situacaoOperacaoPortuaria != Enum.SituacaoOperacaoPortuaria.EmAndamento)
            {
                throw new InvalidOperationException("A operação portuária não está em andamento e não pode ser finalizada.");
            }

            if (dataHoraFim < operacaoPortuaria.dataHoraInicioOperacao)
            {
                throw new ArgumentException("A data e hora de término da operação não pode ser anterior à data e hora de início.", nameof(dataHoraFim));
            }

            var embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);
            var carga = await _operacaoPortuariaRepository.BuscarCargaPelaIdAsync(operacaoPortuaria.idCarga);
            if (embarcacao == null || carga == null)
                throw new InvalidOperationException("A embarcação ou a carga vinculada à operação não foi encontrada.");

            operacaoPortuaria.dataHoraFimOperacao = dataHoraFim;
            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.Concluida;
            carga.situacaoCarga = Enum.SituacaoCarga.Concluida;
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(operacaoPortuaria);
        }
    }
}
