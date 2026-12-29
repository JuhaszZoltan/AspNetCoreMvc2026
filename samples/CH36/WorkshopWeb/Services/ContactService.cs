using Microsoft.Extensions.Options;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Options;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Services;

// 31.3: a kapcsolati űrlap levele.
public class ContactService(
    ApplicationDbContext context, Outbox outbox,
    IOptions<SiteOptions> options, ILogger<ContactService> logger)
{
    public async Task SendAsync(ContactForm form)
    {
        if (!string.IsNullOrEmpty(form.Website))
        {
            // A feladó sikert lát: ne tudja meg, min bukott el.
            logger.LogWarning("Csapdába esett üzenet: {Email}", form.Email);
            return;
        }
        // A feladó mi vagyunk, a látogató címe a válaszcím.
        outbox.Add(options.Value.ContactEmail, $"Üzenet a honlapról: {form.Name}",
            $"{form.Name} ({form.Email}) írta:\n\n{form.Message}", replyTo: form.Email);
        await context.SaveChangesAsync();
    }
}
