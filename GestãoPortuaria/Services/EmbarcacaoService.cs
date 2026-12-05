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

        public async Task<List<Atracacao>> BuscarHistoricoAtracacaoAsync(string numeroIMO)
        {
            var historico = await _embarcacaoRepo.BuscarHistoricoAtracacao(numeroIMO);

            if (historico == null || historico.Count == 0)
            {
                throw new Exception("Nenhuma atracação encontrada para a embarcação com o número IMO fornecido.");
            }

            return historico;
        }

        public async Task AdicionarEmbarcacaoAsync(Embarcacao embarcacao)
        {
            await _embarcacaoRepo.AdicionarAsync(embarcacao);
        }

        public async Task<bool> AtualizarEmbarcacaoAsync(Embarcacao embarcacao)
        {
            if (!await EmbarcacaoExisteAsync(embarcacao.numeroIMO))
                return false;

            await _embarcacaoRepo.AtualizarAsync(embarcacao);
            return true;
        }

        public async Task<(bool Sucesso, string Erro)> RemoverEmbarcacaoAsync(Embarcacao embarcacao)
        {
            if (!await _embarcacaoRepo.EmbarcacaoExiste(embarcacao.numeroIMO))
                return (false, "Não encontrado");

            if (await AtracacaoExisteAsync(embarcacao.numeroIMO))
                return (false, "Não é possível excluir a embarcação, pois existem atracações associadas a ela.");

            await _embarcacaoRepo.RemoverAsync(embarcacao);
            return (true, string.Empty);
        }

        public async Task<(bool Sucesso, string Erro)> RemoverEmbarcacaoAsync(string numeroIMO)
        {
            var embarcacao = await _embarcacaoRepo.BuscarPeloImo(numeroIMO);
            if (embarcacao == null) return (false, "Não encontrado");

            return await RemoverEmbarcacaoAsync(embarcacao);
        }

        public async Task<List<string>> ValidarEmbarcacaoAsync(Embarcacao embarcacao, bool isEdicao = false)
        {
            var erros = new List<string>();

            if (!string.IsNullOrWhiteSpace(embarcacao.numeroIMO) &&
                !isEdicao && await _embarcacaoRepo.EmbarcacaoExiste(embarcacao.numeroIMO))
            {
                erros.Add("Já existe uma embarcação cadastrada com este número IMO.");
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

            if (embarcacao.situacaoOperacional == SituacaoOperacionalEmbarcacao.atracada)
                return (false, "Não é possível inativar uma embarcação que está atracada no momento.");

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
