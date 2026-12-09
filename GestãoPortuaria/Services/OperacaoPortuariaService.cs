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

            Embarcacao embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);

            Atracacao atracacao = await _operacaoPortuariaRepository.BuscarAtracacaoPelaIdAsync(operacaoPortuaria.idAtracacao);
            if (atracacao == null)
            {
                throw new ArgumentException("A atracação especificada não existe.", nameof(operacaoPortuaria.idAtracacao));
            }

            if (!await FuncionarioExisteAsync(operacaoPortuaria.CpfFuncionario))
            {
                throw new ArgumentException("O funcionário responsável não existe.", nameof(operacaoPortuaria.CpfFuncionario));
            }

            if (!await CargaExisteAsync(operacaoPortuaria.idCarga))
            {
                throw new ArgumentException("A carga especificada não existe.", nameof(operacaoPortuaria.idCarga));
            }

            if (!await EmbarcacaoExisteAsync(operacaoPortuaria.IMOembarcacao))
            {
                throw new ArgumentException("A embarcação especificada não existe.", nameof(operacaoPortuaria.IMOembarcacao));
            }

            if (atracacao.situacaoAtracacao != Enum.SituacaoAtracacao.atracado)
            {
                throw new InvalidOperationException("A atracação não está em andamento e não pode ser associada a uma operação portuária.");
            }

            if (embarcacao.situacaoOperacional == Enum.SituacaoOperacionalEmbarcacao.navegacao)
            {
                throw new InvalidOperationException("Não é possível realizar uma operação portuário com uma embarcação que está em navegação");
            }
       

            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.AguardandoInicio;

            await _operacaoPortuariaRepository.AdicionarOperacaoPortuariaAsync(operacaoPortuaria);
        }

        public async Task<bool> AtualizarOperacaoPortuariaAsync(OperacaoPortuaria operacaoPortuaria)
        {
            if (!await OperacaoPortuariaExisteAsync(operacaoPortuaria.idOperacaoPortuaria))
            {
                return false;
            }
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(operacaoPortuaria);
            return true;
        }

        public async Task RemoverOperacaoPortuariaAsync(int idOperacaoPortuaria)
        {
            var operacaoPortuaria = await _operacaoPortuariaRepository.BuscarPelaIdAsync(idOperacaoPortuaria);
            if (operacaoPortuaria == null)
            {
                throw new ArgumentException("A operação portuária especificada não existe.", nameof(idOperacaoPortuaria));
            }
            await _operacaoPortuariaRepository.RemoverOperacaoPortuariaAsync(operacaoPortuaria);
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

            Atracacao atracacao = await _operacaoPortuariaRepository.BuscarAtracacaoPelaIdAsync(operacaoPortuaria.idAtracacao);

            if (atracacao.situacaoAtracacao != Enum.SituacaoAtracacao.atracado)
            {
                throw new InvalidOperationException("A atracação não está em andamento e não pode ser associada a uma operação portuária.");
            }

            if (dataHoraInicio < atracacao.dataAtracacaoReaisChegada)
            {
                throw new ArgumentException("A data e hora de início da operação não pode ser anterior à data e hora de início da atracação.", nameof(dataHoraInicio));
            }

            Embarcacao embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);


            operacaoPortuaria.dataHoraInicioOperacao = dataHoraInicio;
            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.EmAndamento;
            embarcacao.situacaoOperacional = Enum.SituacaoOperacionalEmbarcacao.EmOperacao;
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

            Embarcacao embarcacao = await _operacaoPortuariaRepository.BuscarEmbarcacaoPeloImo(operacaoPortuaria.IMOembarcacao);

            if (embarcacao.situacaoOperacional == Enum.SituacaoOperacionalEmbarcacao.navegacao)
            {
                throw new ArgumentException("Não é possível realizar operações protuárias em uma embarcação em navegação");
            }


            operacaoPortuaria.dataHoraFimOperacao = dataHoraFim;
            operacaoPortuaria.situacaoOperacaoPortuaria = Enum.SituacaoOperacaoPortuaria.Concluida;
            await _operacaoPortuariaRepository.AtualizarOperacaoPortuariaAsync(operacaoPortuaria);
        }
    }
}
