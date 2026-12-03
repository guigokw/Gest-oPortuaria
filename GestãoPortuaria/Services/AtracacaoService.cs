using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoPortuaria.Services
{
    public class AtracacaoService
    {
        private readonly PortoDbContext _context;

        public AtracacaoService(PortoDbContext context)
        {
            _context = context;
        }

        public Embarcacao GetEmbarcacaoByImo(string imo)
        {
            return _context.Embarcacao.FirstOrDefault(e => e.numeroIMO == imo);
        }

        public Berco GetBercoById(int idBerco)
        {
            return _context.Berco.FirstOrDefault(b => b.IdBerco == idBerco);
        }

        // Retorna uma lista de erros (se estiver vazia, está tudo válido!)
        public async Task<List<string>> ValidarAtracacaoAsync(Atracacao atracacao)
        {
            var erros = new List<string>();

            if (GetBercoById(atracacao.idBerco) == null || GetEmbarcacaoByImo(atracacao.ImoEmbarcacao) == null)
            {
                erros.Add("Embarcação ou Berço não encontrados.");
                return erros;
            }

            // Cada regra fica isolada em um método fácil de ler
            ValidarComprimento(atracacao, erros);
            ValidarCaladoEProfundidade(atracacao, erros);
            ValidarSituacaoOperacional(atracacao, erros);
            validarDatas(atracacao, erros);
            validarBercoEEmbarcacao(atracacao, erros);

            return erros;
        }

        private void ValidarComprimento(Atracacao atracacao, List<string> erros)
        {
            if (GetEmbarcacaoByImo(atracacao.ImoEmbarcacao).comprimento > GetBercoById(atracacao.idBerco).comprimentoBerco)
            {
                erros.AddRange("idBerco", "O berço selecionado não é adequado para a embarcação, pois o comprimento da embarcação excede o comprimento do berço.");
            }
        }
        
        private void ValidarCaladoEProfundidade(Atracacao atracacao, List<string> erros)
        { 
            // Exemplo com 10% de folga abaixo da quilha (UKC)
            decimal profundidadeNecessaria = GetEmbarcacaoByImo(atracacao.ImoEmbarcacao).calado * 1.10m;
            if (profundidadeNecessaria > GetBercoById(atracacao.idBerco).profundidadeBerco)
            {
                erros.Add($"Profundidade insuficiente: necessário no mínimo {profundidadeNecessaria:F2}m (com folga de segurança) e o berço tem {GetBercoById(atracacao.idBerco).profundidadeBerco:F2}m.");
            }
        }

        private void ValidarSituacaoOperacional(Atracacao atracacao, List<string> erros)
        {
            var berco = GetBercoById(atracacao.idBerco);
            if (berco.situacaoOperacionalBerco != SituacaoOperacionalBerco.livre)
            {
                erros.Add("O berço selecionado não está disponível para operação no momento.");
            }
        }

        private void validarDatas(Atracacao atracacao, List<string> erros)
        {
            if (atracacao.dataAtracacaoPrevistoChegada >= atracacao.dataAtracacaoPrevistoSaida)
            {
                erros.AddRange("dataAtracacaoPrevistoSaida", "A data de previsão de saída deve ser posterior à data de previsão de chegada.");
            }
            if (atracacao.dataAtracacaoPrevistoChegada < DateTimeOffset.Now)
            {
                erros.Add("A data de previsão de chegada não pode ser anterior à data atual.");
            }
        }

        private void validarBercoEEmbarcacao(Atracacao atracacao, List<string> erros)
        {
            if (BercoUtilizado(atracacao.idBerco))
            {
                erros.Add("O berço selecionado já está em uso para outra atracação.");
            }
            if (EmbarcacaoUtilizada(atracacao.ImoEmbarcacao))
            {
                erros.Add("A embarcação selecionada já está atracada e não pode ser movida para dois berços ao mesmo tempo.");
            }
        }

        private bool BercoUtilizado(int idBerco)
        {
            return _context.Atracacao.Any(a => a.idBerco == idBerco);
        }

        private bool EmbarcacaoUtilizada(string imoEmbarcacao)
        {
            return _context.Atracacao.Any(a => a.ImoEmbarcacao == imoEmbarcacao);
        }


    }
}

