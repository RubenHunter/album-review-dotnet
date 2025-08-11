namespace ReviewManagement.BL.Domain;

using System;
using System.ComponentModel.DataAnnotations;

public class PastDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateOnly date)
        {
            if (date >= DateOnly.FromDateTime(DateTime.Today))
            {
                return new ValidationResult(ErrorMessage ?? "The date must be in the past.");
            }
        }
        return ValidationResult.Success;
    }
}
