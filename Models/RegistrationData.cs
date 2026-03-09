using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
namespace EventEaseApp.Models;

public class USPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) 
            return new ValidationResult("Phone number is required.");

        string phone = value.ToString()!.Trim();

        // Accepts:
        // 5551234567
        // 555-123-4567
        // (555) 123-4567
        // 555.123.4567
        // 555 123 4567
        var pattern = @"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$";

        if (!Regex.IsMatch(phone, pattern))
            return new ValidationResult("Enter a valid US phone number (10 digits).");

        return ValidationResult.Success;
    }
}
public class RegistrationData
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid EventId { get; set; }

    [Required(ErrorMessage = "Your name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Phone Number is required.")]
    [USPhone(ErrorMessage = "Enter a valid US phone number.")]
    public string? Phone { get; set; }

    [Range(1, 20, ErrorMessage = "Attendees must be between 1 and 20.")]
    public int Attendees { get; set; } = 1;

    public string? Notes { get; set; }
}
