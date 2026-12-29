using WorkshopWeb.Models;

namespace WorkshopWeb.Data;

// 1.2: adatbázis helyett egy lista a memóriában; a 3. fejezet cseréli le.
public static class SampleData
{
    public static List<Workshop> Workshops { get; } =
    [
        new Workshop
        {
            Id = 1, Title = "Korongozás kezdőknek",
            Description = "Az első saját tálad a fazekaskorongon.",
            StartsAt = DateTime.Today.AddDays(3).AddHours(17),
            DurationHours = 2.5m, Capacity = 8, Price = 9500,
            IsForBeginners = true
        },
        new Workshop
        {
            Id = 2, Title = "Bögre festése",
            Description = "Kész bögrét díszítünk máz alatti festékkel.",
            StartsAt = DateTime.Today.AddDays(5).AddHours(10),
            DurationHours = 1.5m, Capacity = 12, Price = 6500,
            IsForBeginners = true
        },
        new Workshop
        {
            Id = 3, Title = "Szövés kereten",
            Description = "Falikép készül gyapjúfonalból, egyszerű szövőkereten.",
            StartsAt = DateTime.Today.AddDays(7).AddHours(17),
            DurationHours = 2m, Capacity = 10, Price = 7500,
            IsForBeginners = true
        },
        new Workshop
        {
            Id = 4, Title = "Madáretető építése",
            Description = "Fűrész, fúró, csavarok: a végén hazaviszed az etetőt.",
            StartsAt = DateTime.Today.AddDays(13).AddHours(9),
            DurationHours = 4m, Capacity = 6, Price = 12500,
            IsForBeginners = false
        },
        new Workshop
        {
            Id = 5, Title = "Könyvkötés",
            Description = "Füzet varrott gerinccel, vászonborítóval.",
            StartsAt = DateTime.Today.AddDays(8).AddHours(17),
            DurationHours = 3.5m, Capacity = 8, Price = 9500,
            IsForBeginners = false
        },
        new Workshop
        {
            Id = 6, Title = "Nemezelés gyerekeknek",
            Description = "Színes gyapjúlabda szappanos vízzel, 6 éves kortól.",
            StartsAt = DateTime.Today.AddDays(4).AddHours(10),
            DurationHours = 1.5m, Capacity = 12, Price = 4500,
            IsForBeginners = true
        }
    ];
}
