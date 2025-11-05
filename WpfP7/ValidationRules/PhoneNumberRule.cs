using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfP7.ValidationRules
{
    public class PhoneNumberRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Телефон обязателен для заполнения");
            }
            string digitsOnly = new string(input.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 10)
            {
                return new ValidationResult(false, "Номер телефона должен содержать не менее 10 цифр");
            }

            return ValidationResult.ValidResult;
        }
    }
}
