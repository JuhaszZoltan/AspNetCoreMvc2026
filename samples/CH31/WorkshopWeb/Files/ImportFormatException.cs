namespace WorkshopWeb.Files;

// 30.3: a beolvashatatlan fájl.
// A fájl egésze hibás; az üzenetet a felhasználó kapja meg.
public class ImportFormatException(string message) : Exception(message);
