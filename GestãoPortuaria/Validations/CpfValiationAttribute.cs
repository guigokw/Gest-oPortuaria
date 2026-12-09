using System.ComponentModel.DataAnnotations;

namespace GestãoPortuaria.Validations
{
    public class CpfValiationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success; // Deixe o [Required] cuidar de campos obrigatórios

            string cpf = value.ToString()!;

            // Regra 1: Exatamente 11 caracteres e todos numéricos (sem pontos ou traços)
            if (cpf.Length != 11 || !cpf.All(char.IsDigit))
                return new ValidationResult("O CPF deve conter exatamente 11 dígitos numéricos.");

            // Regra 2: Bloqueia sequências repetidas (ex: 11111111111) e valida dígitos verificadores
            if (!EhCpfMatematicamenteValido(cpf))
                return new ValidationResult("O CPF informado é inválido.");

            return ValidationResult.Success;
        }

        private static bool EhCpfMatematicamenteValido(string digitos)
        {
            if (digitos.Distinct().Count() == 1)
                return false;

            int digito1 = CalcularDigito(digitos, 10);
            int digito2 = CalcularDigito(digitos, 11);

            return (digitos[9] - '0') == digito1 && (digitos[10] - '0') == digito2;
        }

        private static int CalcularDigito(string digitos, int pesoInicial)
        {
            int soma = 0;
            for (int i = 0; i < pesoInicial - 1; i++)
                soma += (digitos[i] - '0') * (pesoInicial - i);

            int resto = (soma * 10) % 11;
            return resto == 10 ? 0 : resto;
        }
    }
}

