using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Mail;

// 20.1: a levelezés beállításai.
// Az appsettings.json „Mail” szakasza.
public class MailOptions
{
    [Required]
    public string From { get; set; } = "korong@example.com";

    // Üresen fájlba írunk: csak fejlesztés közben szabad.
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public string? User { get; set; }
    public string? Password { get; set; }

    [Required]
    public string Folder { get; set; } = "App_Data/Mail";
}
