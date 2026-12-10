using System.ComponentModel.DataAnnotations;

namespace GestãoPortuaria.Validations
{
    public class CNPJValidationAttribute : ValidationAttribute
    {
        public CNPJValidationAttribute()
        {
            ErrorMessage = "O CNPJ informado é inválido.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Se for nulo ou vazio, deixa a validação para o atributo [Required]
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            string cnpj = new string(value.ToString()!.Where(char.IsDigit).ToArray());

            if (!ValidarCnpj(cnpj))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

        private static bool ValidarCnpj(string cnpj)
        {
            if (cnpj.Length != 14)
                return false;

            // Rejeita sequências de dígitos iguais (ex: 00000000000000)
            if (cnpj.Distinct().Count() == 1)
                return false;

            int[] multiplicador1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 2, 3 }; // Atenção: ordem correta abaixo
            int[] mult1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] mult2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCnpj = cnpj.Substring(0, 12);
            int soma = 0;

            for (int i = 0; i < 12; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * mult1[i];

            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            string digito = resto.ToString();
            tempCnpj += digito;
            soma = 0;

            for (int i = 0; i < 13; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * mult2[i];

            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;
            digito += resto.ToString();

            return cnpj.EndsWith(digito);
        }
    }
}

