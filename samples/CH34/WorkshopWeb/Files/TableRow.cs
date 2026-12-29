namespace WorkshopWeb.Files;

// 30.3: a táblázat egy sora.
// Line: hányadik sor a fájlban. A hibaüzenethez kell.
public record TableRow(int Line, string[] Cells);
