using GestãoPortuaria.Enum;
using GestãoPortuaria.Validations.SeuProjetoMvc.Validations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestãoPortuaria.Models
{
    public class Atracacao
    {
        [Key]
        public int idAtracacao { get; set; }

        [ForeignKey("Embarcacao")]
        public string ImoEmbarcacao { get; set; }

        [ForeignKey("Berco")]
        public int idBerco { get; set; }

        [Required(ErrorMessage = "A data de previsão da atracação é obrigatória.")]
        public DateTimeOffset dataAtracacaoPrevistoChegada { get; set; }

        [Required(ErrorMessage = "A data real da atracação é obrigatória.")]
        public DateTimeOffset? dataAtracacaoReaisChegada { get; set; }

        [Required(ErrorMessage = "A data de previsão da saída da atracação é obrigatória.")]
        public DateTimeOffset? dataAtracacaoPrevistoSaida { get; set; }

        [Required(ErrorMessage = "A data real da saída da atracação é obrigatória.")]
        public DateTimeOffset? dataAtracacaoReaisSaida { get; set; }

        [Required(ErrorMessage = "A situação da atracação é obrigatória.")]
        public SituacaoAtracacao situacaoAtracacao { get; set; }


    }
}
