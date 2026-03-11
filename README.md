# Most Frequent Digit

## Uppgift

En C#-metod som tar emot en array av heltal och returnerar den mest förekommande siffran.
Om flera siffror har samma frekvens returneras den lägsta.

## Regler

- Listan kan innehålla positiva och negativa heltal
- En `Dictionary` används för att hålla koll på förekomster
- Koden är optimerad för att kunna hantera stora listor

## Exempel

```
Input:  [1, 3, 2, 3, 4, 1, 3, 2, 2, 2, 5]
Output: 2  (förekommer 4 gånger)

Input:  [7, 7, 5, 5, 1, 1, 1, 2, 2, 2]
Output: 1  (både 1 och 2 har 3 förekomster, men 1 är lägst)
```

## Köra programmet

```bash
dotnet run
```

## Strategi

1. Loopa igenom arrayen och räkna förekomster med en `Dictionary<int, int>`
2. Loopa igenom dictionary:n och hitta talet med högst antal (vid lika, välj det lägsta)
3. Returnera resultatet
