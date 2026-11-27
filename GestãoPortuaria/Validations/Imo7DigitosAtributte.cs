namespace GestãoPortuaria.Validations
{
    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;

    namespace SeuProjetoMvc.Validations
    {
        public class Imo7DigitosAtributte : ValidationAttribute
        {
            public Imo7DigitosAtributte()
            {
                ErrorMessage = "O número IMO deve conter exatamente 7 dígitos numéricos válidos.";
            }

            protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return ValidationResult.Success;

                string digitos = value.ToString()!;

                if (!Regex.IsMatch(digitos, @"^\d{7}$"))
                    return new ValidationResult(ErrorMessage);

                int soma = 0;
                int[] pesos = { 7, 6, 5, 4, 3, 2 };

                for (int i = 0; i < 6; i++)
                {
                    int digitoAtual = digitos[i] - '0';
                    soma += digitoAtual * pesos[i];
                }

                int digitoVerificadorCalculado = soma % 10;
                int digitoVerificadorInformado = digitos[6] - '0';

                if (digitoVerificadorCalculado == digitoVerificadorInformado)
                    return ValidationResult.Success;

                return new ValidationResult(ErrorMessage);
            }
        }
    }

}
