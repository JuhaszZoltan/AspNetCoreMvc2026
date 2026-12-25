-- A régi utalványkezelő adatbázisa. SSMS-ben vagy a VS lekérdezőablakában futtasd.
IF DB_ID(N'KorongRegi') IS NULL CREATE DATABASE KorongRegi COLLATE Hungarian_CI_AS;
GO
USE KorongRegi;
GO
DROP TABLE IF EXISTS Utalvany;
CREATE TABLE Utalvany
(
    Id INT IDENTITY PRIMARY KEY,
    Kod VARCHAR(20) NOT NULL,
    Tipus CHAR(1) NOT NULL,            -- N: normál, C: céges, K: karácsonyi
    Osszeg INT NOT NULL,
    Felhasznalt INT NOT NULL DEFAULT 0,
    Kiallitva DATETIME NOT NULL
);
GO
-- 240 kitalált utalvány, a maihoz képest visszafelé: mindig lesz köztük friss,
-- éppen lejáró és rég lejárt.
WITH Sorszam AS
(
    SELECT TOP (240) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects
)
INSERT INTO Utalvany (Kod, Tipus, Osszeg, Felhasznalt, Kiallitva)
SELECT
    'U' + RIGHT('00000' + CAST(n * 37 AS VARCHAR(10)), 5),
    SUBSTRING('NNCK', n % 4 + 1, 1),
    5000 + n % 7 * 2500,
    CASE WHEN n % 3 = 0 THEN 0 ELSE n % 5 * 1230 + n % 11 * 90 END,
    DATEADD(DAY, -n * 4, CAST(GETDATE() AS DATE))
FROM Sorszam;
GO
