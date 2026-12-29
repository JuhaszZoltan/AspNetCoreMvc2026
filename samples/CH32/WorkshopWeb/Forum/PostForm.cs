using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Forum;

// 32.3: egy hozzászólás szövege; válasznál és szerkesztésnél is ez az űrlap.
public class PostForm
{
    [Display(Name = "Hozzászólás")]
    [Required(ErrorMessage = "Írj valamit, mielőtt elküldöd.")]
    [StringLength(4000, ErrorMessage = "Legfeljebb 4000 karakter.")]
    public string? Text { get; set; }
}
