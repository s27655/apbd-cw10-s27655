using System.ComponentModel.DataAnnotations;

namespace apbd_cw10_s27655.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email jest wymagany.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasło jest wymagane.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
