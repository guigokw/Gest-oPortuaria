using GestãoPortuaria.Enum;
using System.ComponentModel.DataAnnotations;

namespace GestãoPortuaria.Models
{
    public class Berco
    {
        [Key]
        public int IdBerco { get; set; }

        [Required(ErrorMessage = "O nome do berço é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome do berço não pode exceder 100 caracteres.")]
        public string nomeBerco { get; set; }

        [Required(ErrorMessage = "O comprimento do berco é obrigatório.")]
        [Range(typeof(decimal), "150", "400", ErrorMessage = "O comprimento do berço deve estar entre 150 e 400 metros.")]
        public decimal comprimentoBerco { get; set; }

        [Required(ErrorMessage = "A profundidade do berço é obrigatória.")]
        [Range(typeof(decimal), "10", "25", ErrorMessage = "A profundidade do berço deve estar entre 10 e 25 metros.")]
        public decimal profundidadeBerco { get; set; }

        [Required(ErrorMessage = "O calado máximo permitido é obrigatório.")]
        [Range(typeof(decimal), "11", "25", ErrorMessage = "O calado máximo permitido deve estar entre 11 e 25 metros.")]
        public decimal caladoMaximoPermitido { get; set; }

        [Required(ErrorMessage = "O tipo de operação do berço é obrigatório.")]
        public TipoOperacaoBerco tipoOperacaoBerco { get; set; }

        [Required(ErrorMessage = "A situação operacional do berço é obrigatória.")]

        public SituacaoOperacionalBerco situacaoOperacionalBerco { get; set; }




    }
}
