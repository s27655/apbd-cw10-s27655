using System.ComponentModel.DataAnnotations;

namespace apbd_cw10_s27655.ViewModels;

public class AddNoteViewModel
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treść jest wymagana.")]
    public string Content { get; set; } = string.Empty;
}
