# Adatfájlok

A jegyzet 3., 17., 26. és 34. fejezetéhez tartozó fájlok. Minden név és adat kitalált.

| Fájl | Feladat | Tartalom |
|---|---|---|
| [`seed-data-1.cs`](seed-data-1.cs) | 3.2 | a Korong Kézművesház első adatai: 14 foglalkozás, az utolsó szándékosan múltbeli |
| [`seed-data-2.cs`](seed-data-2.cs) | 3.4 | ugyanezek a foglalkozások, kategóriával együtt |
| [`large-data.sql`](large-data.sql) | 17.1 | nagy adatbázis a mérésekhez: 20 000 felhasználó, 5000 foglalkozás, 200 000 jelentkezés; csak külön adatbázisba |
| [`test-pay.cs`](test-pay.cs) | 26.1 | próba-fizetőszolgáltató, valódi pénz nélkül: `dotnet run tools/test-pay.cs` |
| [`legacy-vouchers/`](legacy-vouchers/) | 34.1 | egy régi, MVC 5-ös utalványkezelő: controller, három nézet és az adatbázisa; szándékosan hibás, ne vedd mintának |

A két `.cs` fájl a projekt `Data\SeedData.cs` fájljába kerül: előbb az elsőt másold be, a 3.4-ben cseréld le a másodikra. A foglalkozások dátuma a futtatás napjához igazodik.
