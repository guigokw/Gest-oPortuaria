using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;

namespace GestãoPortuaria.Services
{
    public class BercoService
    {
        private readonly IBercoRepositorio _bercoRepo;

        public BercoService(IBercoRepositorio bercoRepo)
        {
            _bercoRepo = bercoRepo;
        }

        public async Task<List<Berco>> ListarTodosAsync()
            => await _bercoRepo.ListarTodosAsync();

        public async Task<Berco?> ObterPorIdAsync(int idBerco)
            => await _bercoRepo.ObterPorIdAsync(idBerco);

        public async Task<List<string>> ValidarBercoAsync(Berco berco, bool isEdicao = false)
        {
            var erros = new List<string>();

            int? ignorarId = isEdicao ? berco.IdBerco : null;

            if (!string.IsNullOrWhiteSpace(berco.nomeBerco) && await _bercoRepo.NomeJaExisteAsync(berco.nomeBerco, ignorarId))
            {
                erros.Add("Já existe um berço cadastrado com este nome.");
            }

            ValidarDimensoesFisicas(berco, erros);

            return erros;
        }

        public async Task CriarBercoAsync(Berco berco)
        {
            await _bercoRepo.AdicionarAsync(berco);
        }

        public async Task<bool> AtualizarBercoAsync(Berco berco)
        {
            if (!await _bercoRepo.ExisteAsync(berco.IdBerco))
                return false;

            await _bercoRepo.AtualizarAsync(berco);
            return true;
        }

        public async Task<(bool Sucesso, string Erro)> RemoverBercoAsync(int idBerco)
        {
            var berco = await _bercoRepo.ObterPorIdAsync(idBerco);
            if (berco == null) return (false, "Não encontrado");

            if (await _bercoRepo.PossuiAtracacoesVinculadasAsync(idBerco))
            {
                return (false, "Não é possível excluir este berço pois ele possui atracações vinculadas no histórico. Utilize a opção de interditar/inativar.");
            }

            await _bercoRepo.RemoverAsync(berco);
            return (true, string.Empty);
        }

        public async Task<(bool Sucesso, string Erro)> InativarBercoAsync(int idBerco)
        {
            var berco = await _bercoRepo.ObterPorIdAsync(idBerco);
            if (berco == null) return (false, "Não encontrado");

            if (berco.situacaoOperacionalBerco == SituacaoOperacionalBerco.ocupado)
            {
                return (false, "Não é possível interditar um berço que está ocupado por uma embarcação no momento.");
            }

            berco.situacaoOperacionalBerco = SituacaoOperacionalBerco.interditado;
            await _bercoRepo.AtualizarAsync(berco);
            return (true, string.Empty);
        }

        public async Task<HistoricoUtilizacaoViewModel?> ConsultarHistoricoUtilizacaoAsync(int idBerco)
        {
            var berco = await _bercoRepo.ObterPorIdAsync(idBerco);
            if (berco == null) return null;

            var historicoAtracacoes = await _bercoRepo.ObterHistoricoAtracacoesAsync(idBerco);

            return new HistoricoUtilizacaoViewModel
            {
                Berco = berco,
                HistoricoAtracacoes = historicoAtracacoes
            };
        }

        // --- MÉTODOS PRIVADOS DE VALIDAÇÃO ---

        private void ValidarDimensoesFisicas(Berco berco, List<string> erros)
        {
            if (berco.comprimentoBerco <= 0)
                erros.Add("O comprimento do berço deve ser maior que zero.");

            if (berco.profundidadeBerco <= 0)
                erros.Add("A profundidade do berço deve ser maior que zero.");

            if (berco.caladoMaximoPermitido <= 0)
                erros.Add("O calado máximo permitido deve ser maior que zero.");

            if (berco.caladoMaximoPermitido >= berco.profundidadeBerco)
            {
                erros.Add($"O calado máximo permitido ({berco.caladoMaximoPermitido}m) deve ser menor que a profundidade total do berço ({berco.profundidadeBerco}m) para garantir folga abaixo da quilha.");
            }
        }
    }
}

