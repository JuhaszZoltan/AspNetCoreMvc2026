using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Forum;

// 32.3: új téma: cím és az első hozzászólás.
public class TopicForm : PostForm
{
    [Display(Name = "Hová tartozik?")]
    [Required(ErrorMessage = "Válassz a listából.")]
    public int? BoardId { get; set; }

    [Display(Name = "A téma címe")]
    [Required(ErrorMessage = "Adj címet a témának.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "A cím 5–120 karakter legyen.")]
    public string? Title { get; set; }
}
