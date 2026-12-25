-- Nagy adatbázis a 17. fejezet méréseihez:
-- 20 000 felhasználó, 5 000 foglalkozás, 200 000 jelentkezés.
-- Csak külön, üres adatbázisba futtasd! A nevek kitaláltak.
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

IF (SELECT COUNT(*) FROM Workshops) > 100
BEGIN
    RAISERROR('Ebben az adatbázisban már van sok adat.', 16, 1);
    RETURN;
END;

-- Számok 1-től 200 000-ig
SELECT TOP (200000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
INTO #Numbers
FROM sys.all_columns AS a CROSS JOIN sys.all_columns AS b;

INSERT INTO AspNetUsers (Id, FullName, UserName, NormalizedUserName,
    Email, NormalizedEmail, EmailConfirmed, PhoneNumberConfirmed,
    TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
SELECT CONCAT('user-', N), CONCAT('Vendég ', N),
    CONCAT('vendeg', N, '@example.com'), CONCAT('VENDEG', N, '@EXAMPLE.COM'),
    CONCAT('vendeg', N, '@example.com'), CONCAT('VENDEG', N, '@EXAMPLE.COM'),
    1, 0, 0, 1, 0
FROM #Numbers WHERE N <= 20000;

-- Az elmúlt öt és fél év és a következő hetek, naponta két-három foglalkozás
DECLARE @firstId int = (SELECT MAX(Id) FROM Workshops);
DECLARE @start datetime2 = DATEADD(DAY, -1980, CAST(CAST(GETDATE() AS date) AS datetime2));
INSERT INTO Workshops (Title, Description, StartsAt, DurationHours,
    Capacity, Price, IsForBeginners, CategoryId)
SELECT CONCAT(CHOOSE(N % 6 + 1, N'Korongozás', N'Szövés', N'Fafaragás',
        N'Könyvkötés', N'Üvegfestés', N'Kosárfonás'), ' ', N),
    N'Mérésekhez készült foglalkozás.',
    DATEADD(HOUR, 9 + N % 9, DATEADD(DAY, N * 2 / 5, @start)),
    2, 60, 4000 + N * 37 % 90 * 100, N % 3 / 2, N % 5 + 1
FROM #Numbers WHERE N <= 5000 ORDER BY N;

-- Foglalkozásonként 40 különböző vendég, három-hét héttel a kezdés előtt
INSERT INTO Bookings (WorkshopId, UserId, Seats, CreatedAt)
SELECT w.Id, CONCAT('user-', (n.N * 7919 + (n.N - 1) / 5000 * 13) % 20000 + 1),
    n.N % 3 + 1, DATEADD(MINUTE, -(30240 + n.N * 7 % 40000), w.StartsAt)
FROM #Numbers AS n
JOIN Workshops AS w ON w.Id = @firstId + (n.N - 1) % 5000 + 1
ORDER BY n.N;

UPDATE STATISTICS Workshops;
UPDATE STATISTICS Bookings;
UPDATE STATISTICS AspNetUsers;

SELECT (SELECT COUNT(*) FROM AspNetUsers) AS Users,
    (SELECT COUNT(*) FROM Workshops) AS Workshops,
    (SELECT COUNT(*) FROM Bookings) AS Bookings;
