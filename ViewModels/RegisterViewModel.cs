using System.ComponentModel.DataAnnotations;

namespace StudentPortal.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Email міндетті")]
    [EmailAddress(ErrorMessage = "Email пішімі дұрыс емес")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Аты міндетті")]
    [Display(Name = "Аты")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [Display(Name = "Тегі")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Құпиясөз кемінде 8 таңбадан тұрсын")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді растау міндетті")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөзді растау")]
    [Compare("Password", ErrorMessage = "Құпиясөздер сәйкес келмейді")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
