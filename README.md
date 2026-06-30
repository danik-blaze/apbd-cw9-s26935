Tutaj użyto SQLite, bo nie wymaga instalacji żadnego serwera bazy danych ani Dockera — wystarczy plik `university.db`, który jest już dołączony do projektu.

```bash
dotnet run
```

`http://localhost:5000/swagger`


## Odpowiedzi

**1. Co oznacza ORM i jaki problem rozwiązuje EF Core?**

ORM mapuje tabele bazy danych na klasy C#. EF Core eliminuje pisanie surowego SQL przy CRUD.

**2. Czym różni się Database First od Code First?**

W Code First klasy C# są punktem wyjścia, a migracje tworzą bazę. W Database First baza już istnieje, a klasy generuje scaffolding. Tu baza jest źródłem prawdy.

**3. Dlaczego nie edytujemy plików wygenerowanych przez scaffolding?**

Bo `scaffold --force` je nadpisze. Własną logikę dodajemy w klasach `partial` w osobnych plikach.

**4. Do czego służy AsNoTracking()?**

Wyłącza Change Tracker dla zapytania. Używamy przy odczycie (listy, dashboardy), bo jest szybsze.

**5. Co to jest problem N+1?**

Pobranie listy N obiektów i osobne zapytanie dla każdego z nich. Unikamy przez Include lub projekcję do DTO.

**6. Jak działa Change Tracker?**

Śledzi stan encji (Unchanged, Modified, Added, Deleted). Po zmianie właściwości i wywołaniu SaveChangesAsync() generuje odpowiedni SQL.

**7. Kiedy projekcja zamiast Include?**

Projekcja, gdy potrzebujemy tylko części pól i odpowiedzi z wielu tabel naraz. Include, gdy potrzebujemy pełnych encji.
