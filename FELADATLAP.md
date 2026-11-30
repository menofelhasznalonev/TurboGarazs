# TURBOGARÁZS 2.0 – WPF + OOP dolgozat

**Név:** ___________________________________   **Osztály:** __________   **Dátum:** ______________

**Környezet:** .NET Framework 4.7.2, C# 7.3 (nem .NET 8)  |  **Megnyitás:** `TurboGarazs.sln`

**Munkaidő:** 2 × 45 perc (90 perc)  |  **Összesen:** 100 pont

## A feladat története
Készíts egy mini autóverseny-játékot WPF-ben! A főablak már tartalmazza a járműlistát,
a versenyzést és az állapotjelzőket. Fejezd be az OOP-logikát, adj hozzá egy gombot,
és készíts két külön megjelenő ablakot.

A feladatban **három modell** van: `Jarmu`, `Auto`, `Motor`. A két utóbbi a `Jarmu`
osztályból öröklődik. Nem kell új modellt vagy adatbázist készítened.

## 1. OOP – működjön a verseny és a javítás! (30 pont)
**A `Models` mappában dolgozz.**

- **7 pont:** `Jarmu.Versenyez()` – ha az állapot 20 alatti, térjen vissza 0-val; különben +10 pont, −10 állapot és visszatérés 10-zel.
- **7 pont:** `Jarmu.Javit()` – +25 állapot, de az érték legfeljebb 100 lehet.
- **8 pont:** `Auto.Versenyez()` – `override`: +15 pont, −10 állapot, csak legalább 20-as állapot esetén.
- **8 pont:** `Motor.Versenyez()` – `override`: +20 pont, −15 állapot, csak legalább 20-as állapot esetén.

A meglévő öröklődést (`Auto : Jarmu`, `Motor : Jarmu`) és konstruktorokat használd.

## 2. MainWindow – új gomb és ablaknyitás (20 pont)

- **8 pont:** a meglévő két gomb mellé készíts egy harmadikat: **„Adatlap”** (`Click="Adatlap_Click"`). A megjelenés illeszkedjen a játékhoz, például lila háttérrel, fehér szöveggel. Szükség szerint módosítsd a `Grid.ColumnDefinitions` részt.
- **6 pont:** `Adatlap_Click`: a kiválasztott `Jarmu` objektummal nyiss `AdatlapWindow`-t a **`Show()`** metódussal. Állítsd be az `Owner` tulajdonságot is.
- **6 pont:** `Javitas_Click`: a kiválasztott `Jarmu` objektummal nyiss `MuhelyWindow`-t a **`ShowDialog()`** metódussal. Állítsd be az `Owner` tulajdonságot is.

**Figyeld meg:** az Adatlap mellett a főablakra át lehet kattintani, a Műhely mellett nem.

## 3. AdatlapWindow – nem modális ablak (20 pont)

A `AdatlapWindow.xaml` és `.xaml.cs` fájlokból készíts adatlapot!

- **10 pont:** jelenjen meg címsor, az öt adat (`Nev`, `Tipus`, `Sebesseg`, `Allapot`, `Pont`) és egy **„Bezárás”** gomb. Használj egyszerű `Border`, `StackPanel`, `TextBlock`, `Button` elemeket és legalább két színt.
- **7 pont:** az ablak konstruktorában jelenítsd meg a kapott `Jarmu` adatait az öt `TextBlock`-ban. A vezérlők neve legyen: `NevText`, `TipusText`, `SebessegText`, `AllapotText`, `PontText`.
- **3 pont:** a Bezárás gomb `Click="Bezar_Click"` eseményében hívd meg a `Close()` metódust.

## 4. MuhelyWindow – modális ablak (25 pont)

- **10 pont:** alakíts ki könnyen áttekinthető műhelyablakot címmel, a jármű nevével és állapotával, továbbá **„Javítás”** és **„Mégse”** gombbal. Legyen legalább egy `Border`, színes háttér és megfelelő térköz. A szükséges nevek: `NevText`, `AllapotText`; események: `Javit_Click`, `Megse_Click`.
- **8 pont:** a `Javit_Click` hívja a kapott jármű `Javit()` metódusát, majd jelezze a sikeres befejezést `DialogResult = true;` segítségével.
- **3 pont:** a `Megse_Click` bezárja az ablakot javítás nélkül (`Close()`).
- **4 pont:** a `ShowDialog()` után a `MainWindow` frissítse az állapotjelzőket a már meglévő `Frissit()` metódussal.

## 5. Tesztelés (5 pont)

Mutasd be, hogy:

1. Az autó 15, a motor 20 pontot kap versenyenként.
2. 20 alatti állapottal nem indulhat verseny, és az állapot sosem lesz 100 fölött.
3. Adatlap nyitva tartásakor használható a főablak, a Műhely nyitva tartásakor nem.
4. Mindkét külön ablak bezárható, Mégse esetén a jármű állapota nem változik.

## Fontos megkötések

- **Ne használj:** `Window.Resources`, `Style`, `Setter`, `ControlTemplate`, `DataTemplate`, adatbázis vagy MVVM megoldást.
- Használhatsz: `Grid`, `StackPanel`, `Border`, `TextBlock`, `Button`, `ListBox`, `ProgressBar`.
- Az osztályok és ablakok elnevezéseit tartsd meg.
- A megoldás legyen futtatható, a `TurboGarazs.sln` megoldásfájlt ne töröld.

**Pontozás:** OOP 30 + főablak 20 + adatlap 20 + műhely 25 + tesztelés 5 = **100 pont**.
