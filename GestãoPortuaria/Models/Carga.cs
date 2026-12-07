using GestãoPortuaria.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestãoPortuaria.Models
{
    public class Carga
    {

        [Key]
        public int idCarga { get; set; }

        [Required(ErrorMessage = "O a descrição é obrigatória.")]
        [StringLength(1000, MinimumLength = 25, ErrorMessage = "A descrição não pode exceder 1000 caracteres.")]
        public string descricaoCarga { get; set; }

        [Required(ErrorMessage = "O tipo de carga é obrigatório.")]
        public TipoCarga tipoCarga { get; set; }

        [Required(ErrorMessage = "O peso da carga é obrigatório.")]
        [Range(typeof(decimal), "1", "4000000", ErrorMessage = "O peso da carga deve estar entre 1 e 4000000 toneladas.")]
        public decimal pesoCarga { get; set; }

        [Required(ErrorMessage = "A quantidade da carga é obrigatória.")]
        [Range(typeof(decimal), "1", "5000000", ErrorMessage = "A quantidade da carga deve estar entre 1 e 5000000.")]
        public decimal quantidadeCarga { get; set; }

        [Required(ErrorMessage = "A unidade de medida é obrigatória.")]
        public UnidadeMedida unidadeMedida { get; set; }

        [Required(ErrorMessage = "A origem da carga é obrigatória.")]
        public string origemCarga { get; set; }

        [Required(ErrorMessage = "O destino da carga é obrigatório.")]
        public string destinoCarga { get; set; }

        [ForeignKey("Empresa")]
       
        public string cnpjEmpresa { get; set; }

        public SituacaoCarga situacaoCarga { get; set; }
    }
}
