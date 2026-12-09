using GestãoPortuaria.Enum;
using GestãoPortuaria.Validations;
using System.ComponentModel.DataAnnotations;

namespace GestãoPortuaria.Models
{
    public class Funcionario
    {
        [Key]
        [CpfValiationAttribute]
        public string CPF { get; set; }

        [Required(ErrorMessage = "O nome do funcionário é obrigatório.")]       
        [StringLength(100, ErrorMessage = "O nome do funcionário não pode exceder 100 caracteres.")]
        public string NomeFuncionario { get; set; }

        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        [Required(ErrorMessage = "O e-mail do funcionário é obrigatório.")]
        public string EmailFuncionario { get; set; }

        [Required(ErrorMessage = "O cargo do funcionário é obrigatório.")]
        public CargoFuncionario CargoFuncionario { get; set; }
        
        [Required(ErrorMessage = "A data de contratação do funcionário é obrigatória.")]
        public DateTimeOffset dataContratacao { get; set; }

        [Required(ErrorMessage = "A situação do funcionário é obrigatória.")]
        public SituacaoFuncionario SituacaoFuncionario { get; set; }


    }
}
