namespace WorkshopWeb.Options;

// 35.1: a kapcsolók neve.
// Minden kapcsolónak van gazdája és lejárata. Ha letelt: a kapcsoló és a vesztes ág törlendő.
public static class FeatureFlags
{
    // Próba a tavaszi szezonra, lejár: 2027-06-30.
    public const string Waitlist = "Waitlist";
}
