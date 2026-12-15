# 1. Opis projektu

University Rental System to konsolowa aplikacja napisana w jezyku C#, ktora umozliwia zarzadzanie wypozyczalnia sprzetu na uczelni.

System pozwala na dodawanie sprzetu i uzytkownikow, obsluge wypozyczen oraz zwrotow, naliczanie kar za opoznienia i generowanie podstawowych raportow.

# 2. Technologie

- C#
- .NET 11
- Git
- GitHub

# 3. Funkcjonalnosci

### Zarzadzanie sprzetem
- Dodawanie laptopow, projektorow i aparatow fotograficznych.
- Przegladanie listy sprzetu.
- Kontrola dostepnosci sprzetu.
- Obsluga statusow: Available, Rented i Unavailable.

### Zarzadzanie uzytkownikami
- Dodawanie studentow i pracownikow.
- Przegladanie listy uzytkownikow.
- Rozroznianie typow uzytkownikow.

### Wypozyczenia i zwroty
- Wypozyczanie dostepnego sprzetu.
- Kontrola limitow aktywnych wypozyczen:
  - Student - maksymalnie 2 wypozyczenia.
  - Employee - maksymalnie 5 wypozyczen.
- Rejestrowanie zwrotow.
- Automatyczne naliczanie kar za opoznienia.
- Domyslna kara wynosi 5 zl za kazdy dzien opoznienia.

### Raporty
- Liczba wszystkich urzadzen.
- Liczba dostepnych i wypozyczonych urzadzen.
- Liczba uzytkownikow i wypozyczen.
- Suma naliczonych kar.
- Lista przeterminowanych aktywnych wypozyczen.
- Historia wypozyczen.

# 4. Architektura projektu

Projekt zostal podzielony na kilka warstw odpowiedzialnych za rozne obszary dzialania aplikacji.

### Models

Warstwa modeli reprezentuje podstawowe obiekty systemu.

- `Equipment` - abstrakcyjna klasa bazowa sprzetu.
- `Laptop`, `Projector`, `Camera` - konkretne typy sprzetu.
- `User` - abstrakcyjna klasa bazowa uzytkownika.
- `Student`, `Employee` - konkretne typy uzytkownikow.
- `Rental` - reprezentuje pojedyncze wypozyczenie.

### Enums

Zawiera typy wyliczeniowe wykorzystywane w aplikacji:

- `EquipmentStatus` - okresla status sprzetu.
- `UserType` - okresla typ uzytkownika.

### Services

Warstwa odpowiedzialna za logike biznesowa.

- `EquipmentService` - zarzadzanie sprzetem.
- `UserService` - zarzadzanie uzytkownikami.
- `RentalService` - obsluga wypozyczen, zwrotow i naliczania kar.
- `ReportService` - przygotowywanie danych do raportow.

### UI

- `ConsoleMenu` - obsluga interakcji z uzytkownikiem za pomoca menu konsolowego.

### Program.cs

Punkt wejscia aplikacji. Tworzy wymagane serwisy i przekazuje je do menu konsolowego.

# 5. Decyzje projektowe

### Dziedziczenie

Zastosowano dziedziczenie w celu ograniczenia powtarzania kodu.

Klasy `Laptop`, `Projector` i `Camera` dziedzicza po `Equipment`, natomiast `Student` i `Employee` dziedzicza po `User`.

Dzieki temu wspolne wlasciwosci i zachowania znajduja sie w klasach bazowych, a klasy pochodne przechowuja dane charakterystyczne dla danego typu obiektu.

### Enkapsulacja

Zastosowano ograniczenie dostepu do wybranych wlasciwosci.

Przykladowo status sprzetu jest modyfikowany za pomoca metod `MarkAsRented()`, `MarkAsReturned()` i `MarkAsUnavailable()`, zamiast bezposredniej zmiany wlasciwosci z zewnatrz.

Pozwala to kontrolowac poprawnosc zmian stanu obiektow.

### Podzial odpowiedzialnosci

Kazdy serwis odpowiada za okreslony obszar dzialania systemu. Dzieki temu logika biznesowa nie jest bezposrednio umieszczona w menu konsolowym.

`RentalService` korzysta z `EquipmentService` i `UserService`, aby weryfikowac dostepnosc sprzetu oraz uprawnienia uzytkownika do kolejnego wypozyczenia.

### Dependency Injection

Zaleznosci pomiedzy serwisami sa przekazywane przez konstruktory.

Takie rozwiazanie ogranicza powiazania miedzy klasami i ulatwia ich testowanie oraz dalszy rozwoj.

### Walidacja danych

Walidacja zostala umieszczona w konstruktorach modeli oraz metodach odpowiedzialnych za operacje biznesowe.

Chroni to system przed tworzeniem nieprawidlowych obiektow i wykonywaniem niedozwolonych operacji.

# 6. Uruchomienie aplikacji

Wymagany jest zainstalowany .NET SDK.

Po sklonowaniu repozytorium nalezy przejsc do katalogu projektu i wykonac:

```bash
dotnet restore
dotnet build
dotnet run
```

# 7. Przykladowy scenariusz demonstracyjny

1. Dodanie studenta i pracownika.
2. Dodanie laptopa, projektora i aparatu.
3. Wypozyczenie sprzetu studentowi.
4. Proba ponownego wypozyczenia tego samego urzadzenia.
5. Proba przekroczenia limitu wypozyczen studenta.
6. Zwrocenie sprzetu przed terminem.
7. Zwrocenie sprzetu po terminie i naliczenie kary.
8. Wyswietlenie raportow.

# 8. Ograniczenia

Aplikacja przechowuje dane w pamieci podczas dzialania programu. Po jego zam