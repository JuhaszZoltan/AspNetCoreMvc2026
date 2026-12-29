using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Models;

namespace WorkshopWeb.Chat;

// 33.2: amit a feladó küld. Az oldal űrlapja és a JSON-kérés is ez.
public class MessageForm
{
    [Display(Name = "Üzenet")]
    [Required(ErrorMessage = "Írj valamit, mielőtt elküldöd.")]
    [StringLength(ChatMessage.MaxLength, ErrorMessage = "Legfeljebb 2000 karakter.")]
    public string? Text { get; set; }

    // 33.3: az újraküldésnél ugyanaz marad. A Guid? miatt derül ki, ha kimaradt.
    [Required(ErrorMessage = "Hiányzik az üzenet azonosítója.")]
    public Guid? ClientId { get; set; }
}
