using Microsoft.AspNetCore.Identity;

namespace WorkshopWeb.Services;

// 9.1: az Identity hibaüzenetei magyarul.
public class HungarianIdentityErrors : IdentityErrorDescriber
{
    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateUserName),
            Description = "Ezzel az e-mail-címmel már regisztráltak."
        };
    }

    // A felhasználónév nálunk az e-mail-cím.
    public override IdentityError InvalidUserName(string? userName)
    {
        return new IdentityError
        {
            Code = nameof(InvalidUserName),
            Description = "Az e-mail-címben csak ékezet nélküli betű, szám "
                + "és a -._@+ jelek lehetnek."
        };
    }

    public override IdentityError InvalidToken()
    {
        return new IdentityError
        {
            Code = nameof(InvalidToken),
            Description = "Ez a hivatkozás lejárt, vagy már felhasználtad. Kérj újat!"
        };
    }

    public override IdentityError PasswordTooShort(int length)
    {
        return new IdentityError
        {
            Code = nameof(PasswordTooShort),
            Description = $"A jelszó legalább {length} karakter legyen."
        };
    }

    public override IdentityError PasswordRequiresDigit()
    {
        return new IdentityError
        {
            Code = nameof(PasswordRequiresDigit),
            Description = "A jelszóban legyen számjegy."
        };
    }
}
