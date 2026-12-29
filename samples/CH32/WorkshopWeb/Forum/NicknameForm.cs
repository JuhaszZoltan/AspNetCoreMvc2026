using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Forum;

// 32.1: a becenév. Csak betű, szám, szóköz, pont, kötőjel és aláhúzás lehet benne.
public class NicknameForm
{
    [Display(Name = "Becenév")]
    [Required(ErrorMessage = "Válassz egy becenevet.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "3–30 karakter legyen.")]
    [RegularExpression(@"[\p{L}\d][\p{L}\d ._-]*[\p{L}\d]",
        ErrorMessage = "Betűvel vagy számmal kezdődjön és végződjön, közben szóköz, pont, kötőjel és aláhúzás is lehet.")]
    public string? Nickname { get; set; }

    public string? ReturnUrl { get; set; }
}
