using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class AtracacaoService
    {
        private readonly IAtracacaoRepositorio _atracacaoRepo;

        public AtracacaoService(IAtracacaoRepositorio atracacaoRepo)
        {
            _atracacaoRepo = atracacaoRepo;
        }

        public async Task<List<Atracacao>> ListarTodasAsync()
            => await _atracacaoRepo.ListarTodasAsync();

        public async Task<Atracacao?> ObterPorIdAsync(int idAtracacao)
            => await _atracacaoRepo.ObterPorIdAsync(idAtracacao);

        public async Task<List<Atracacao>> ConsultarAtracoesAtuaisAsync()
            => await _atracacaoRepo.ListarAtracoesAtuaisAsync();

        public async Task<List<Atracacao>> ConsultarProgramacaoFuturaAsync()
            => await _atracacaoRepo.ListarProgramacaoFuturaAsync();

        public async Task<List<Atracacao>> ConsultarHistoricoAsync()
            => await _atracacaoRepo.ListarHistoricoAsync();

        // Validações para Agendar / Editar Atracação
        public async Task<List<string>> ValidarAgendamentoAsync(Atracacao atracacao, bool isEdicao = false)
        {
            var erros = new List<string>();

            var berco = await _atracacaoRepo.ObterBercoPorIdAsync(atracacao.idBerco);
            var embarcacao = await _atracacaoRepo.ObterEmbarcacaoPorImoAsync(atracacao.ImoEmbarcacao);

            if (berco == null || embarcacao == null)
            {
                erros.Add("Embarcação ou Berço não encontrados.");
                return erros;
            }

            if (embarcacao.situacaoOperacional == SituacaoOperacionalEmbarcacao.inativa)
                erros.Add("Não é possível agendar uma atracação para uma embarcação inativa.");

            if (isEdicao)
            {
                var existente = await _atracacaoRepo.ObterPorIdAsync(atracacao.idAtracacao);
                if (existente == null || existente.situacaoAtracacao != SituacaoAtracacao.previsto)
                    erros.Add("Somente atracações previstas podem ser editadas. Use as ações operacionais para alterar seu estado.");
            }

            ValidarComprimento(embarcacao, berco, erros);
            ValidarCaladoEProfundidade(embarcacao, berco, erros);
            ValidarBercoDisponivelParaAgendamento(berco, erros);
            ValidarDatasPrevistas(atracacao, erros, isEdicao);

            int? ignorarId = isEdicao ? atracacao.idAtracacao : null;
            await ValidarConflitoDeAgendaAsync(atracacao, erros, ignorarId);

            return erros;
        }

        // Funcionalidade: Agendar atracação
        public async Task AgendarAtracacaoAsync(Atracacao atracacao)
        {
            atracacao.situacaoAtracacao = SituacaoAtracacao.previsto;
            atracacao.dataAtracacaoReaisChegada = null;
            atracacao.dataAtracacaoReaisSaida = null;

            await _atracacaoRepo.AdicionarAsync(atracacao);
        }

        public async Task<bool> AtualizarAtracacaoAsync(Atracacao atracacao)
        {
            var existente = await _atracacaoRepo.ObterPorIdAsync(atracacao.idAtracacao);
            if (existente == null || existente.situacaoAtracacao != SituacaoAtracacao.previsto)
                return false;

            existente.ImoEmbarcacao = atracacao.ImoEmbarcacao;
            existente.idBerco = atracacao.idBerco;
            existente.dataAtracacaoPrevistoChegada = atracacao.dataAtracacaoPrevistoChegada;
            existente.dataAtracacaoPrevistoSaida = atracacao.dataAtracacaoPrevistoSaida;

            await _atracacaoRepo.AtualizarAsync(existente);
            return true;
        }

        public async Task<(bool Sucesso, string Erro)> CancelarAtracacaoAsync(int idAtracacao)
        {
            var atracacao = await _atracacaoRepo.ObterPorIdAsync(idAtracacao);
            if (atracacao == null) return (false, "Não encontrado");

            if (atracacao.situacaoAtracacao != SituacaoAtracacao.previsto)
                return (false, "Somente atracações previstas podem ser canceladas. Atracações iniciadas ou concluídas permanecem no histórico.");

            atracacao.situacaoAtracacao = SituacaoAtracacao.cancelado;
            await _atracacaoRepo.AtualizarAsync(atracacao);
            return (true, string.Empty);
        }

        // Funcionalidade: Registrar chegada
        public async Task<(bool Sucesso, string Erro)> RegistrarChegadaAsync(int idAtracacao)
        {
            var atracacao = await _atracacaoRepo.ObterPorIdAsync(idAtracacao);
            if (atracacao == null) return (false, "Não encontrado");

            if (atracacao.situacaoAtracacao != SituacaoAtracacao.previsto)
                return (false, "Apenas atracações com situação 'Previsto' podem ter a chegada registrada.");

            var berco = await _atracacaoRepo.ObterBercoPorIdAsync(atracacao.idBerco);
            var embarcacao = await _atracacaoRepo.ObterEmbarcacaoPorImoAsync(atracacao.ImoEmbarcacao);

            if (berco == null || embarcacao == null)
                return (false, "Berço ou embarcação não encontrados.");

            if (berco.situacaoOperacionalBerco != SituacaoOperacionalBerco.livre)
                return (false, "O berço selecionado não está livre no momento para receber a embarcação.");

            if (embarcacao.situacaoOperacional == SituacaoOperacionalEmbarcacao.inativa)
                return (false, "Uma embarcação inativa não pode iniciar uma atracação.");

            if (embarcacao.situacaoOperacional == SituacaoOperacionalEmbarcacao.atracada)
                return (false, "Esta embarcação já consta como atracada em outro berço.");

            atracacao.dataAtracacaoReaisChegada = DateTimeOffset.Now;
            atracacao.situacaoAtracacao = SituacaoAtracacao.atracado;

            berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.ocupado;
            embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.atracada;

            await _atracacaoRepo.SalvarAlteracoesAsync();
            return (true, string.Empty);
        }

        // Funcionalidade: Registrar saída
        public async Task<(bool Sucesso, string Erro)> RegistrarSaidaAsync(int idAtracacao)
        {
            var atracacao = await _atracacaoRepo.ObterPorIdAsync(idAtracacao);
            if (atracacao == null) return (false, "Não encontrado");

            if (atracacao.situacaoAtracacao != SituacaoAtracacao.atracado || atracacao.dataAtracacaoReaisChegada == null)
                return (false, "Não é possível registrar a saída pois a embarcação não está atracada.");

            var agora = DateTimeOffset.Now;
            if (agora <= atracacao.dataAtracacaoReaisChegada)
                return (false, "A data e horário reais de saída devem ser posteriores à chegada.");

            if (await _atracacaoRepo.PossuiOperacoesNaoFinalizadasAsync(idAtracacao))
                return (false, "A embarcação não pode sair enquanto houver operações portuárias em aberto.");

            var berco = await _atracacaoRepo.ObterBercoPorIdAsync(atracacao.idBerco);
            var embarcacao = await _atracacaoRepo.ObterEmbarcacaoPorImoAsync(atracacao.ImoEmbarcacao);

            atracacao.dataAtracacaoReaisSaida = agora;
            atracacao.situacaoAtracacao = SituacaoAtracacao.operacao_concluida;

            if (berco != null)
                berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.livre;

            if (embarcacao != null)
                embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.navegacao;

            await _atracacaoRepo.SalvarAlteracoesAsync();
            return (true, string.Empty);
        }

        // --- REGRAS PRIVADAS DE VALIDAÇÃO ---

        private void ValidarComprimento(Embarcacao embarcacao, Berco berco, List<string> erros)
        {
            if (embarcacao.comprimento > berco.comprimentoBerco)
            {
                erros.Add($"Comprimento incompatível: a embarcação possui {embarcacao.comprimento}m e o berço comporta no máximo {berco.comprimentoBerco}m.");
            }
        }

        private void ValidarCaladoEProfundidade(Embarcacao embarcacao, Berco berco, List<string> erros)
        {
            decimal profundidadeNecessaria = embarcacao.calado * 1.10m; // 10% de folga abaixo da quilha
            if (profundidadeNecessaria > berco.profundidadeBerco)
            {
                erros.Add($"Profundidade insuficiente: necessário no mínimo {profundidadeNecessaria:F2}m (com folga de segurança) e o berço possui {berco.profundidadeBerco:F2}m.");
            }
        }

        private void ValidarBercoDisponivelParaAgendamento(Berco berco, List<string> erros)
        {
            // Se o berço estiver interditado ou em manutenção, não aceita agendamentos
            // (Se estiver 'ocupado' agora, pode aceitar agendamento para o futuro, desde que não haja conflito de horário)
            if (berco.situacaoOperacionalBerco != SituacaoOperacionalBerco.livre &&
                berco.situacaoOperacionalBerco != SituacaoOperacionalBerco.ocupado)
            {
                erros.Add("O berço selecionado está indisponível (interditado ou em manutenção) para novos agendamentos.");
            }
        }

        private void ValidarDatasPrevistas(Atracacao atracacao, List<string> erros, bool isEdicao)
        {
            if (atracacao.dataAtracacaoPrevistoChegada >= atracacao.dataAtracacaoPrevistoSaida)
            {
                erros.Add("A data/hora prevista de saída deve ser posterior à data/hora prevista de chegada.");
            }

            if (!isEdicao && atracacao.dataAtracacaoPrevistoChegada < DateTimeOffset.Now)
            {
                erros.Add("A data/hora prevista de chegada não pode ser anterior ao momento atual.");
            }
        }

        private async Task ValidarConflitoDeAgendaAsync(Atracacao atracacao, List<string> erros, int? ignorarId)
        {
            if (await _atracacaoRepo.ExisteConflitoHorarioBercoAsync(
                atracacao.idBerco,
                atracacao.dataAtracacaoPrevistoChegada,
                (DateTimeOffset)atracacao.dataAtracacaoPrevistoSaida,
                ignorarId))
            {
                erros.Add("Já existe outra atracação agendada ou em andamento para este berço neste intervalo de datas/horários.");
            }

            if (await _atracacaoRepo.ExisteConflitoHorarioEmbarcacaoAsync(
                atracacao.ImoEmbarcacao,
                atracacao.dataAtracacaoPrevistoChegada,
                (DateTimeOffset)atracacao.dataAtracacaoPrevistoSaida,
                ignorarId))
            {
                erros.Add("Esta embarcação já possui uma atracação agendada ou em andamento neste intervalo de datas/horários.");
            }
        }
    }
}


