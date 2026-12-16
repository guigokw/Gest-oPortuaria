using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using GestãoPortuaria.Enum;

namespace GestãoPortuaria.Services
{
    public class EmbarcacaoService
    {
        private readonly IEmbarcacaoRepository _embarcacaoRepo;

        public EmbarcacaoService(IEmbarcacaoRepository embarcacaoRepo)
        {
            _embarcacaoRepo = embarcacaoRepo;
        }

        public async Task<List<Embarcacao>> ListarTodasEmbarcacoesAsync()
        => await _embarcacaoRepo.Index();   

        public async Task<Embarcacao?> BuscarEmbarcacaoPorImoAsync(string numeroIMO)
        {
            if (string.IsNullOrWhiteSpace(numeroIMO))
                throw new ArgumentException("O número IMO não pode ser nulo ou vazio.", nameof(numeroIMO));

            return await _embarcacaoRepo.BuscarPeloImo(numeroIMO);
        }

        public async Task<List<Embarcacao>> BuscarEmbarcacaoPorNomeAsync(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome não pode ser nulo ou vazio.", nameof(nome));

            return await _embarcacaoRepo.BuscarPorNome(nome);
        }

        public async Task<bool> EmbarcacaoExisteAsync(string numeroIMO)
        => await _embarcacaoRepo.EmbarcacaoExiste(numeroIMO);

        public async Task<bool> AtracacaoExisteAsync(string numeroIMO)
        => await _embarcacaoRepo.AtracacaoExiste(numeroIMO);

        public Task<List<Atracacao>> BuscarHistoricoAtracacaoAsync(string numeroIMO)
        {
            return _embarcacaoRepo.BuscarHistoricoAtracacao(numeroIMO);
        }

        public async Task AdicionarEmbarcacaoAsync(Embarcacao embarcacao)
        {
            await _embarcacaoRepo.AdicionarAsync(embarcacao);
        }

        public async Task<bool> AtualizarEmbarcacaoAsync(Embarcacao embarcacao)
        {
            if (!await EmbarcacaoExisteAsync(embarcacao.numeroIMO))
                return false;

            var erros = await ValidarEmbarcacaoAsync(embarcacao, isEdicao: true);
            if (erros.Count > 0)
                return false;

            await _embarcacaoRepo.AtualizarAsync(embarcacao);
            return true;
        }

        public async Task<List<string>> ValidarEmbarcacaoAsync(Embarcacao embarcacao, bool isEdicao = false)
        {
            var erros = new List<string>();

            if (!string.IsNullOrWhiteSpace(embarcacao.numeroIMO) &&
                !isEdicao && await _embarcacaoRepo.EmbarcacaoExiste(embarcacao.numeroIMO))
            {
                erros.Add("Já existe uma embarcação cadastrada com este número IMO.");
            }

            if (isEdicao && embarcacao.situacaoOperacional == SituacaoOperacionalEmbarcacao.inativa &&
                await _embarcacaoRepo.PossuiAtracacoesNaoFinalizadasAsync(embarcacao.numeroIMO))
            {
                erros.Add("A embarcação não pode ser inativada enquanto houver atracações agendadas ou em andamento.");
            }

            return erros;
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _embarcacaoRepo.SalvarAlteracoes();
        }

        public async Task<(bool Sucesso, string Erro)> InativarEmbarcacaoAsync(string numeroIMO)
        {
            var embarcacao = await _embarcacaoRepo.BuscarPeloImo(numeroIMO);
            if (embarcacao == null) return (false, "Não encontrado");

            if (await _embarcacaoRepo.PossuiAtracacoesNaoFinalizadasAsync(numeroIMO))
                return (false, "Não é possível inativar uma embarcação enquanto houver atracações agendadas ou em andamento.");

            embarcacao.situacaoOperacional = SituacaoOperacionalEmbarcacao.inativa;
            await _embarcacaoRepo.AtualizarAsync(embarcacao);
            return (true, string.Empty);
        }

        public async Task<bool> InativarEmbarcacao(string numeroIMO)
        {
            var resultado = await InativarEmbarcacaoAsync(numeroIMO);
            return resultado.Sucesso;
        }
    }
}
