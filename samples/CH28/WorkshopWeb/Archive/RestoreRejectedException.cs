namespace WorkshopWeb.Archive;

// 28.3: a visszatöltés akadálya.
// Az üzenetét a munkatárs is látja.
public class RestoreRejectedException(string message) : Exception(message);
