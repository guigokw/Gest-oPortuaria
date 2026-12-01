using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using GestãoPortuaria.Validations;
using GestãoPortuaria.Validations.SeuProjetoMvc.Validations;
using GestãoPortuaria.Enum;

namespace GestãoPortuaria.Models
{
    [Index(nameof(numeroIMO), IsUnique = true)]
    public class Embarcacao
    {
        [Key]     
        [Required(ErrorMessage = "O número IMO é obrigatório.")]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "O número IMO deve conter exatamente 7 caracteres.")]
        [Imo7DigitosAtributte]
        public string numeroIMO { get; set; }

        [Required(ErrorMessage = "O nome da embarcação é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome da embarcação não pode exceder 100 caracteres.")]
        public string NomeEmbarcacao { get; set; }


        [Required(ErrorMessage = "A bandeira é obrigatória.")]
        public string bandeira { get; set; }

        [Required(ErrorMessage = "O tipo de embarcação é obrigatório.")]
        public TipoEmbarcacao TipoEmbarcacao { get; set; }

        [Required(ErrorMessage = "A capacidade de carga é obrigatória.")]
        [Range(typeof(decimal), "0", "5000000", ErrorMessage = "A capacidade de carga deve estar entre 0 e 5000000 toneladas.")]
        public decimal capacidadeCarga { get; set; }

        [Required(ErrorMessage = "O comprimento da embarcação é obrigatório.")]
        [Range(typeof(decimal), "0", "400", ErrorMessage = "O comprimento da embarcação deve estar entre 0 e 400.")]
        public decimal comprimento { get; set; }

        [Required(ErrorMessage = "O calado da embarcação é obrigatório.")]
        [Range(typeof(decimal), "0.5", "25", ErrorMessage = "O calado da embarcação deve estar entre 0.5 e 25.")]
        public decimal calado { get; set; }


        [Required(ErrorMessage = "O calado da embarcação é obrigatório.")]
        public SituacaoOperacionalEmbarcacao situacaoOperacional { get; set; }

    }
}
