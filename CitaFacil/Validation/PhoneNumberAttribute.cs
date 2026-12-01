using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CitaFacil.Validation;

public class PhoneNumberAttribute : ValidationAttribute
{
    public PhoneNumberAttribute()
    {
        ErrorMessage = "Ingresa un número de teléfono válido";
    }

    public override bool IsValid(object? value)
    {
        if (value is not string phone || string.IsNullOrWhiteSpace(phone))
        {
            return true;
        }

        if (!Regex.IsMatch(phone.Trim(), @"^\+?[\d\s().-]+$"))
        {
            return false;
        }

        var digits = new string(phone.Where(char.IsDigit).ToArray());

        return digits.Length == 10 || (digits.Length == 11 && digits.StartsWith('1'));
    }
}