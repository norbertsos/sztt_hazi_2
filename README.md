# SzTT – II. házi feladat: Könyvklub és olvasókör rendszer

Szoftvertechnológia és technikák, II. házi feladat.

**Készítette:** Sós Norbert (DN3KO2), Figura Márton Ferenc (YSRRMG)

## Leírás

Offline konzolos C# program könyvklubok kezelésére. Az adatokat induláskor egy JSON-fájlból
tölti be, és memóriában kezeli.

## Tartalom

| Mappa | Tartalom |
|---|---|
| `docs/` | Dokumentáció |
| `src/` | Az alkalmazás forráskódja |
| `tests/` | Unit tesztek, a konzolos program tesztjei, terheléses teszt |

## Futtatás

.NET 8 SDK kell.

```powershell
dotnet run --project src\Konyvklub.Cli
```

Alapból a `data.json`-t tölti be, más fájl argumentumként adható meg:

```powershell
dotnet run --project src\Konyvklub.Cli -- sajat_adatok.json
```

## Tesztek

```powershell
dotnet test
```

Csak a terheléses teszt: `dotnet test --filter Category=Load`

## Állapot

| Rész | Állapot |
|---|---|
| Követelményspecifikáció | kész |
| Rendszerterv | kész |
| Implementáció | kész |
| Tesztelés | kész |
| Telepítési és felhasználói dokumentáció | kész |
