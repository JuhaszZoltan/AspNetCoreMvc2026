using Microsoft.Extensions.Options;
using WorkshopWeb.Options;

namespace WorkshopWeb.Files;

// 18.2: a tároló mappás változata.
public class LocalFileStorage : IFileStorage
{
    private readonly string folder;

    public LocalFileStorage(IOptions<SiteOptions> options, IWebHostEnvironment environment)
    {
        // Relatív útnál az alkalmazás mappájától számít, teljes útnál önmaga marad.
        folder = Path.Combine(environment.ContentRootPath, options.Value.UploadFolder);
        Directory.CreateDirectory(folder);
    }

    public async Task<string> SaveAsync(byte[] content, string extension)
    {
        // Saját név: a feltöltő fájlneve soha nem kerül a lemezre.
        string name = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(Path.Combine(folder, name), content);
        return name;
    }

    public Stream? OpenRead(string name)
    {
        string path = Path.Combine(folder, Path.GetFileName(name));
        return File.Exists(path) ? File.OpenRead(path) : null;
    }

    public void Delete(string name)
    {
        File.Delete(Path.Combine(folder, Path.GetFileName(name)));
    }
}
