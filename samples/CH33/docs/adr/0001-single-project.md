# 1. Egy projekt, mappákra bontva

Dátum: 2026-12-25. Állapot: elfogadva.

## Helyzet

Az alkalmazást ketten írjuk, egy adatbázisa és egy felülete van. Felmerült, hogy
négy projektre bontsuk (Domain, Application, Infrastructure, Web).

## Döntés

Marad egy projekt. A mappák közötti irányt az `ArchitectureTests` ellenőrzi.

## Következmények

- Új funkcióhoz nem kell négy projektben dolgozni.
- A `BookingService` közvetlenül az EF Core-t használja, ezért adatbázis nélkül
  nem tesztelhető. Elfogadjuk: a zárolást úgyis csak igazi adatbázissal lehet
  kipróbálni.
- Újra elővesszük, ha lesz egy második belépési pont (például egy mobil API
  külön szerveren), vagy ha ötnél többen dolgozunk rajta.
