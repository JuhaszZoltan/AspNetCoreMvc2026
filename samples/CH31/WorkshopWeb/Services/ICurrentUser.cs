namespace WorkshopWeb.Services;

// 17.3: a napló csak annyit kér, ki dolgozik éppen; a HttpContextről nem tud.
public interface ICurrentUser
{
    string? Id { get; }
}
