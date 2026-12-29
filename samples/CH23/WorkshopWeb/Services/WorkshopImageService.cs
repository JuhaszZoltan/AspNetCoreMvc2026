using WorkshopWeb.Files;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;

namespace WorkshopWeb.Services;

// 18.2: a fájl és az adatbázissor együtt változik, pedig közös tranzakciójuk nincs.
public class WorkshopImageService(IUnitOfWork unitOfWork, IFileStorage storage)
{
    // false, ha a fájl nem használható kép.
    public async Task<bool> SetAsync(Workshop workshop, Stream upload)
    {
        byte[]? image = ImageProcessor.Normalize(upload);
        if (image is null)
        {
            return false;
        }
        // A sorrend számít: bárhol áll meg, a látogató ép képet lát.
        string? oldName = workshop.ImageName;
        workshop.ImageName = await storage.SaveAsync(image, ImageProcessor.Extension);
        await unitOfWork.SaveAsync();
        if (oldName is not null)
        {
            storage.Delete(oldName);
        }
        return true;
    }

    public async Task RemoveAsync(Workshop workshop)
    {
        string? oldName = workshop.ImageName;
        workshop.ImageName = null;
        await unitOfWork.SaveAsync();
        if (oldName is not null)
        {
            storage.Delete(oldName);
        }
    }
}
