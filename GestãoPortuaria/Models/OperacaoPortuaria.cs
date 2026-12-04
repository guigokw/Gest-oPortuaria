using GestãoPortuaria.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestãoPortuaria.Models
{
    public class OperacaoPortuaria
    {
        [Key]
        public int idOperacaoPortuaria { get; set; }

        [Required(ErrorMessage = "O tipo de operação portuária é obrigatório.")]
        public TipoOperacao tipoOperacaoPortuaria { get; set; }

        [ForeignKey("Embarcacao")]
        public string IMOembarcacao { get; set; }

        [ForeignKey("atracacao")]
        public int idAtracacao { get; set; }

        [ForeignKey("Carga")]
        public int idCarga { get; set; }

        [ForeignKey("Funcionario")]
        public string CpfFuncionario { get; set; }

        [Required(ErrorMessage = "A data e hora de início da operação são obrigatórias.")]
        public DateTimeOffset dataHoraInicioOperacao { get; set; }

        [Required(ErrorMessage = "A data e hora de término da operação são obrigatórias.")]
        public DateTimeOffset? dataHoraFimOperacao { get; set; }

        [Required(ErrorMessage = "A quantidade de carga movimentada é obrigatória.")]
        public SituacaoOperacaoPortuaria situacaoOperacaoPortuaria { get; set; }

    }
}
