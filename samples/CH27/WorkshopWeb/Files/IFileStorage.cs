namespace WorkshopWeb.Files;

// 18.2: a tároló felülete.
// Hol vannak a fájlok, az a hívóra nem tartozik: mappa vagy felhő.
public interface IFileStorage
{
    // A visszakapott név kerül az adatbázisba.
    Task<string> SaveAsync(byte[] content, string extension);

    // null, ha nincs ilyen fájl.
    Stream? OpenRead(string name);

    void Delete(string name);
}
