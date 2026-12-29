namespace WorkshopWeb.Models;

// 8.2: a hibaoldal modellje. A RequestId alapján a hiba a naplóban is megtalálható.
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
