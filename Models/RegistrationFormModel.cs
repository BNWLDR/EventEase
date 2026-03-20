using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public sealed class RegistrationFormModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Range(1, 8, ErrorMessage = "Party size must be between 1 and 8.")]
    public int PartySize { get; set; } = 1;
}
