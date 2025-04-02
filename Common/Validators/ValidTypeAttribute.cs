using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Common.Validators
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ValidTypeAttribute : ValidationAttribute
    {
        private readonly Type _typeContainer;

        public ValidTypeAttribute(Type typeContainer)
        {
            _typeContainer = typeContainer;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var validValues = _typeContainer
                .GetFields()
                .Where(f => f.IsLiteral && !f.IsInitOnly)
                .Select(f => f.GetValue(null)?.ToString());

            if (validValues.Contains(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var validValuesString = string.Join(", ", validValues);
            return new ValidationResult(
                $"El valor '{value}' no es válido. Los valores permitidos son: {validValuesString}."
            );
        }
    }
}
