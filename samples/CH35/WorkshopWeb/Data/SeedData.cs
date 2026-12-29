using WorkshopWeb.Models;

namespace WorkshopWeb.Data;

// 3.2: kezdőadatok. A dátumok a mai naphoz képest számolódnak, ezért a lista sosem évül el.
public static class SeedData
{
    public static void Fill(ApplicationDbContext context)
    {
        FillWorkshops(context);
        FillProducts(context);
        FillPickupPoints(context);
        FillSuppliers(context);
    }

    private static void FillWorkshops(ApplicationDbContext context)
    {
        // Minden frissítésnél lefut, de csak az üres táblát tölti fel.
        if (context.Workshops.Any())
        {
            return;
        }

        context.Workshops.AddRange(
            new Workshop
            {
                Title = "Korongozás kezdőknek",
                Description = "Az első saját tálad a fazekaskorongon.",
                EnglishTitle = "Pottery wheel for beginners",
                EnglishDescription = "Your very first bowl on the potter's wheel.",
                StartsAt = DateTime.Today.AddDays(3).AddHours(17),
                DurationHours = 2.5m, Capacity = 8, Price = 9500,
                IsForBeginners = true, CategoryId = 1
            },
            new Workshop
            {
                Title = "Mázazás és égetés",
                Description = "A már kiszárított tárgyak mázat kapnak, és a kemencébe kerülnek.",
                StartsAt = DateTime.Today.AddDays(10).AddHours(16.5),
                DurationHours = 3m, Capacity = 8, Price = 11000,
                IsForBeginners = false, CategoryId = 1
            },
            new Workshop
            {
                Title = "Bögre festése",
                Description = "Kész bögrét díszítünk máz alatti festékkel.",
                EnglishTitle = "Paint a mug",
                EnglishDescription = "We decorate a finished mug with underglaze colours.",
                StartsAt = DateTime.Today.AddDays(5).AddHours(10),
                DurationHours = 1.5m, Capacity = 12, Price = 6500,
                IsForBeginners = true, CategoryId = 1
            },
            new Workshop
            {
                Title = "Szövés kereten",
                Description = "Falikép készül gyapjúfonalból, egyszerű szövőkereten.",
                EnglishTitle = "Weaving on a frame",
                EnglishDescription = "A wall hanging made of wool yarn on a simple frame.",
                StartsAt = DateTime.Today.AddDays(7).AddHours(17),
                DurationHours = 2m, Capacity = 10, Price = 7500,
                IsForBeginners = true, CategoryId = 2
            },
            new Workshop
            {
                Title = "Nemezelés gyerekeknek",
                Description = "Színes gyapjúlabda szappanos vízzel, 6 éves kortól.",
                StartsAt = DateTime.Today.AddDays(4).AddHours(10),
                DurationHours = 1.5m, Capacity = 12, Price = 4500,
                IsForBeginners = true, CategoryId = 2
            },
            new Workshop
            {
                Title = "Horgolt kosár",
                Description = "Vastag pamutzsinórból, az alapszemek ismeretében.",
                StartsAt = DateTime.Today.AddDays(12).AddHours(17.5),
                DurationHours = 2.5m, Capacity = 10, Price = 7000,
                IsForBeginners = false, CategoryId = 2
            },
            new Workshop
            {
                Title = "Batikolás",
                Description = "Pólót vagy kendőt festünk kötözéssel. A pólót hozd magaddal!",
                StartsAt = DateTime.Today.AddDays(18).AddHours(15),
                DurationHours = 2m, Capacity = 10, Price = 6000,
                IsForBeginners = true, CategoryId = 2
            },
            new Workshop
            {
                Title = "Fakanál faragása",
                Description = "Kés, vájókés és egy darab hársfa.",
                EnglishTitle = "Carve a wooden spoon",
                EnglishDescription = "A knife, a hook knife and a piece of linden wood.",
                StartsAt = DateTime.Today.AddDays(6).AddHours(16),
                DurationHours = 3m, Capacity = 6, Price = 9000,
                IsForBeginners = true, CategoryId = 3
            },
            new Workshop
            {
                Title = "Madáretető építése",
                Description = "Fűrész, fúró, csavarok: a végén hazaviszed az etetőt.",
                StartsAt = DateTime.Today.AddDays(13).AddHours(9),
                DurationHours = 4m, Capacity = 6, Price = 12500,
                IsForBeginners = false, CategoryId = 3
            },
            new Workshop
            {
                Title = "Ékszerdoboz",
                Description = "Fogazott sarkú doboz diófából, gyakorlottaknak.",
                StartsAt = DateTime.Today.AddDays(20).AddHours(9),
                DurationHours = 5m, Capacity = 6, Price = 15000,
                IsForBeginners = false, CategoryId = 3
            },
            new Workshop
            {
                Title = "Könyvkötés",
                Description = "Füzet varrott gerinccel, vászonborítóval.",
                StartsAt = DateTime.Today.AddDays(8).AddHours(17),
                DurationHours = 3.5m, Capacity = 8, Price = 9500,
                IsForBeginners = false, CategoryId = 4
            },
            new Workshop
            {
                Title = "Papírmerítés",
                Description = "Új papír régi újságból, préselt virággal.",
                StartsAt = DateTime.Today.AddDays(9).AddHours(16),
                DurationHours = 2m, Capacity = 10, Price = 5500,
                IsForBeginners = true, CategoryId = 4
            },
            new Workshop
            {
                Title = "Origami estek",
                Description = "Daru, béka, doboz: egy óra hajtogatás.",
                StartsAt = DateTime.Today.AddDays(15).AddHours(18),
                DurationHours = 1m, Capacity = 15, Price = 2500,
                IsForBeginners = true, CategoryId = 4
            },
            new Workshop
            {
                Title = "Üvegfestés",
                Description = "Mécsestartót festünk kontúrral és átlátszó színekkel.",
                StartsAt = DateTime.Today.AddDays(-14).AddHours(16),
                DurationHours = 2m, Capacity = 10, Price = 5000,
                IsForBeginners = true, CategoryId = 5
            });
        context.SaveChanges();
    }

    private static void FillProducts(ApplicationDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        Dictionary<string, Tag> tags = context.Tags.ToDictionary(t => t.Name);
        context.Products.AddRange(
            new Product
            {
                Name = "Levegőn száradó agyag, 1 kg",
                Description = "Kemence nélkül is megköt, utána festhető.",
                Price = 2490, Stock = 40,
                Tags = [tags["Gyerekeknek"], tags["Kezdőknek"], tags["Természetes anyag"]]
            },
            new Product
            {
                Name = "Mintázókészlet, 8 darab",
                Description = "Fa és fém szerszámok agyaghoz, vászontokban.",
                Price = 5990, Stock = 12,
                Tags = [tags["Ajándéknak"]]
            },
            new Product
            {
                Name = "Szövőkeret kezdőknek",
                Description = "Bükkfa keret, vetélővel és fésűvel.",
                Price = 11900, Stock = 5,
                Tags = [tags["Ajándéknak"], tags["Kezdőknek"]]
            },
            new Product
            {
                Name = "Gyapjúfonal, 100 g",
                Description = "Magyar merinói gyapjú, natúr színben.",
                Price = 1890, Stock = 60,
                Tags = [tags["Természetes anyag"]]
            },
            new Product
            {
                Name = "Faragókés tokkal",
                Description = "Rozsdamentes penge, kőrisfa nyél.",
                Price = 8490, Stock = 3
            },
            new Product
            {
                Name = "Merített papír, 10 ív",
                Description = "Kézzel készült, préselt virággal.",
                Price = 3200, Stock = 0
            });
        context.SaveChanges();
    }

    private static void FillPickupPoints(ApplicationDbContext context)
    {
        if (context.PickupPoints.Any())
        {
            return;
        }
        context.PickupPoints.AddRange(
            new PickupPoint
            {
                Name = "Fonalas pult", Address = "3100 Salgótarján, Piac tér 2.",
                Latitude = 48.0987, Longitude = 19.8030
            },
            new PickupPoint
            {
                Name = "Agyagos műhely", Address = "2660 Balassagyarmat, Fazekas utca 5.",
                Latitude = 48.0730, Longitude = 19.2961
            },
            new PickupPoint
            {
                Name = "Papírbolt a sarkon", Address = "3060 Pásztó, Malom köz 1.",
                Latitude = 47.9202, Longitude = 19.6983
            });
        context.SaveChanges();
    }

    private static void FillSuppliers(ApplicationDbContext context)
    {
        if (context.Suppliers.Any())
        {
            return;
        }

        context.Suppliers.AddRange(
            new Supplier
            {
                Name = "Agyagbánya Kft.", Email = "rendeles@agyagbanya.example",
                Materials =
                [
                    new Material { Code = "AG-10", Name = "Fehér agyag", Unit = "10 kg", Price = 5900 },
                    new Material { Code = "AG-11", Name = "Samottos agyag", Unit = "10 kg", Price = 6400 },
                    new Material { Code = "MZ-01", Name = "Átlátszó máz", Unit = "1 l", Price = 4200 },
                    new Material { Code = "MZ-07", Name = "Kobaltkék máz", Unit = "1 l", Price = 7800 }
                ]
            },
            new Supplier
            {
                Name = "Fonalvilág Bt.", Email = "bolt@fonalvilag.example",
                Materials =
                [
                    new Material { Code = "1001", Name = "Gyapjúfonal, natúr", Unit = "100 g", Price = 1290 },
                    new Material { Code = "1002", Name = "Gyapjúfonal, kék", Unit = "100 g", Price = 1390 },
                    new Material { Code = "2001", Name = "Pamutzsinór", Unit = "50 m", Price = 2450 }
                ]
            },
            new Supplier
            {
                Name = "Rönk és Deszka Kft.", Email = "iroda@ronk.example",
                Materials =
                [
                    new Material { Code = "HARS-20", Name = "Hársfa hasáb", Unit = "db", Price = 890 },
                    new Material { Code = "DIO-08", Name = "Dióléc", Unit = "m", Price = 3100 }
                ]
            });
        context.SaveChanges();
    }
}
