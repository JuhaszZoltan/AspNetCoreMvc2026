namespace WorkshopWeb.Forum;

// 32.3: vagy az új hozzászólás azonosítója, vagy az, hogy miért nem került be.
public record PostResult(int? PostId, string? Error = null)
{
    public static PostResult Fail(string message) => new(null, message);
}
