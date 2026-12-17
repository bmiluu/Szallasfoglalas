# Szállásfoglalási rendszer – ASP.NET Core Web API

.NET 10, ASP.NET Core Web API, Entity Framework Core Code First és SQLite alapú projekt.

## Előfeltételek
- .NET 10 SDK
- Visual Studio 2026 – opcionális

## Indítás

A parancsokat a `PensionBooking` mappában kell futtatni.

```bash
dotnet --version
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
```

Ha a `dotnet-ef` már telepítve van:

```bash
dotnet tool update --global dotnet-ef --version 10.0.0
```

Első adatbázis létrehozása:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Az alkalmazás elindítása:

```bash
dotnet run --urls http://localhost:5000
```

Swagger: `http://localhost:5000/swagger`

Az alkalmazás elindulásakor migrálódik az adatbázist, majd létrehozódnak a kezdeti adatokat, ha az adatbázis még üres. A migrációt ettől függetlenül a fenti parancsokkal előzetesen létre kell hozni.

## Kötelező adatmodell
- `RoomType`: szobatípus
- `Room`: szoba
- `Guest`: vendég
- `Booking`: foglalás
- `Review`: értékelés

[<img src="database-diagram.png">](https://github.com/bmiluu/Szallasfoglalas/blob/master/database-diagram.png?raw=true)

A kapcsolatok és főbb megszorítások a `Data/PensionDbContext.cs` fájlban vannak konfigurálva. A törlés idegen kulcsoknál korlátozott (`Restrict`), hogy foglalással rendelkező vendég, szoba, szobatípus ne legyen véletlenül törölhető.

## Végpontok
| Mód | Végpont | Leírás |
|---|---|---|
| GET/POST | `/api/roomtypes` | Szobatípusok listázása/létrehozása |
| GET/PUT/DELETE | `/api/roomtypes/{id}` | Szobatípus részlete/módosítás/törlés |
| GET/POST | `/api/rooms` | Szobák listázása/létrehozása |
| GET | `/api/rooms/available?checkIn=...&checkOut=...&guests=2` | Szabad szobák keresése |
| GET/POST | `/api/guests` | Vendégek listázása/létrehozása |
| GET/POST | `/api/bookings` | Foglalások listázása/létrehozása |
| PUT | `/api/bookings/{id}` | Foglalás módosítása |
| PATCH | `/api/bookings/{id}/status` | Állapotváltás |
| POST | `/api/bookings/{id}/cancel` | Foglalás lemondása |
| GET/POST | `/api/reviews` | Értékelések listázása/létrehozása |
| GET | `/api/statistics/occupancy` | Szobatípusonkénti foglalási összesítés |
| GET | `/api/statistics/revenue` | Havi bevételi összesítés |
| GET | `/api/statistics/ratings` | Szobánkénti átlagértékelés |
| GET | `/api/statistics/top-guests` | Legtöbbet foglaló vendégek |

A listázó végpontok lapozása `page` és `pageSize` paraméterekkel lehetséges; a foglalások szűrhetők `status`, `guestId`, `from`, `to` paraméterekkel.

## Üzleti szabályok
1. Csak aktív szoba foglalható.
2. A vendégek száma nem haladhatja meg a szobatípus kapacitását.
3. Az érkezés dátuma korábbi a távozás dátumánál.
4. Ugyanarra a szobára átfedő, nem lemondott foglalás nem rögzíthető.
5. A teljes ár az éjszakák száma × a szobatípus éjszakánkénti ára.
6. Állapotváltás csak az engedélyezett sorrendben lehetséges: Pending → Confirmed → CheckedIn → CheckedOut; Pending/Confirmed állapotból lemondás lehetséges.
7. Lemondás csak az érkezés napja előtt lehetséges.
8. Értékelés csak CheckedOut állapotú foglalásra adható, foglalásonként legfeljebb egy.

## Tesztelés
A `PensionBooking.http` fájl sikeres és hibás kérések kipróbálására szolgáló példákat tartalmaz. A port induláskor 5000-es legyen.

## Git
```bash
git init
git add .
git commit -m "Initial ASP.NET Core booking API"
```

## Fontos további fejlesztési/ellenőrzési feladatok
- Automatizált tesztprojekt és integrációs tesztek hozzáadása.
- Párhuzamos foglalási kérések adatbázis-szintű védelme tranzakcióval/megfelelő konkurenciakezeléssel.
- A statisztikai foglaltság üzleti definíciójának pontosítása (jelenlegi végpont foglalásszámot ad szobatípusonként).
- A törlési szabályok és az adatbázis-migrációk csapat általi ellenőrzése.
