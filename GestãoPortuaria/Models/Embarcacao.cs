using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using GestãoPortuaria.Validations;
using GestãoPortuaria.Validations.SeuProjetoMvc.Validations;

namespace GestãoPortuaria.Models
{
    public class Embarcacao
    {
        [Key]     
        public int IdEmbarcacao { get; set; }

        [Required(ErrorMessage = "O nome da embarcação é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome da embarcação não pode exceder 100 caracteres.")]
        public string NomeEmbarcacao { get; set; }

        [Required(ErrorMessage = "O número IMO é obrigatório.")]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "O número IMO deve conter exatamente 7 caracteres.")]
        [Imo7DigitosAtributte]
        public string numeroIMO { get; set; }

        [Required(ErrorMessage = "A bandeira é obrigatória.")]
        public string bandeira { get; set; }


    }
}
