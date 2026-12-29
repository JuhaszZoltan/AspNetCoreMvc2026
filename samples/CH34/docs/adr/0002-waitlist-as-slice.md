# 2. A várólista külön szeletben, MediatR nélkül

Dátum: 2026-12-25. Állapot: elfogadva.

## Helyzet

A várólista önálló funkció: a jelentkezés nem függ tőle, és lehet, hogy egy év
múlva kivesszük. A megrendelő kérése: „próbáljuk ki egy szezonban”.

## Döntés

- Minden fájlja a `Features/Waitlist` mappában van.
- A jelentkezés a `SeatsFreed` eseménnyel szól, és nem tudja, ki figyel rá.
- Az eseményt saját, húszsoros osztály továbbítja. A MediatR ugyanezt tudja, de
  a 13-as verziótól kereskedelmi licencű, és nekünk egy eseményünk van.

## Következmények

- A figyelők a kiváltó tranzakcióban futnak. Ha a várólista hibázik, a lemondás
  is meghiúsul. Ezért figyelő nem hív külső szolgáltatást, csak a postaládába ír.
- A meglévő funkciókat nem szervezzük át. Két elrendezés él egymás mellett:
  új, önálló funkció szeletbe kerül, a régi bővítése a régi helyére.
