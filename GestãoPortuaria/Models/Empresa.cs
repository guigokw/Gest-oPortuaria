using GestãoPortuaria.Enum;
using GestãoPortuaria.Validations;
using System.ComponentModel.DataAnnotations;

namespace GestãoPortuaria.Models
{
    public class Empresa
    {
        [Key]
        [CNPJValidation(ErrorMessage = "O CNPJ informado é inválido.")]
        public string CNPJ { get; set; }

        [Required(ErrorMessage = "A razão social da empresa é obrigatória.")]
        [StringLength(100, ErrorMessage = "A razão social da empresa não pode exceder 100 caracteres.")]
        public string RazaoSocial { get; set; }

        [Required(ErrorMessage = "O Nome fantasia é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome fantasia não pode exceder 100 caracteres.")]
        public string NomeFantasia { get; set; }

        [Required(ErrorMessage = "O endereço da empresa é obrigatório.")]
        [StringLength(200, ErrorMessage = "O endereço da empresa não pode exceder 200 caracteres.")]
        public string EnderecoEmpresa { get; set; }

        [Required(ErrorMessage = "O telefone da empresa é obrigatório.")]
        [Phone(ErrorMessage = "O telefone informado não é válido.")]
        public string TelefoneEmpresa { get; set; }

        [Required(ErrorMessage = "O e-mail da empresa é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        public string EmailEmpresa { get; set; }

        [Required(ErrorMessage = "O tipo da empresa é obrigatório.")]
        public TipoEmpresa TipoEmpresa { get; set; }

        [Required(ErrorMessage = "A situação cadastral da empresa é obrigatória.")]
        public SituacaoCadastralEmpresa SituacaoCadastral { get; set; }
    }
}
