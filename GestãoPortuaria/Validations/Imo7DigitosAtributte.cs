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

                return ValidationResult.Success;
            }
        }
    }

}
