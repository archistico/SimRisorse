# RC109 — Magazzini superiori e squadre da 10

**29/12/2026.** Gate F1 superato, **1400/1400 test** (Core 248, Application 636, Infrastructure 262, Desktop 254). Settantacinque campagne su settantacinque completate; due esecuzioni hanno prodotto CSV identici. I risultati di RC107 sono rimasti identici.

```powershell
dotnet run --project tools/SimRisorse.Simulation -c Release -- --benchmark-e4b-higher-mint --output NUOVA_CARTELLA
```

## Tempo fino a una Zecca a pieno regime

| Zecca | Squadre extra | Solo Magazzini Base, 2 ricercatori | Magazzini superiori, 2 ricercatori | Magazzini superiori, 4 ricercatori |
| --- | ---: | ---: | ---: | ---: |
| Grande | 4 | 1h 25m | 1h 24m | 1h 26m |
| Grande | 8 | 1h 05m | 1h 05m | 1h 09m |
| Grande | 16 | 1h 03m | 1h 02m | 1h 06m |
| Avanzata | 4 | 4h 56m | 3h 30m | 3h 32m |
| Avanzata | 8 | 3h 01m | 2h 33m | 2h 18m |
| Avanzata | 16 | 2h 05m | 2h 16m | 1h 46m |

Per l'Avanzata con 8 squadre i Magazzini passano da 41 a 8 (6 con 4 ricercatori) e il Legno lavorato speso in Magazzini da 28.096 a 4.159 (3.627).

## Che cosa ne segue

1. **Il problema dell'Avanzata è risolto**, senza rate: fino a 1h 26m in meno.
2. **La ricerca diventa una scelta.** Con produzione molto alta e solo 2 ricercatori, Logistica rallenta (2h 16m contro 2h 05m); con 4 conviene sempre, per l'Avanzata. Per la Grande cambia poco.
3. Per questo i costi di Logistica (120 e 360 punti) **restano quelli previsti**.

## Limiti

- Script dichiarati, non strategie ottimali; decisioni ogni 60 secondi, Logistica acquistata subito dopo Industria I.
- Prove su salvataggi generati dai test con le regole precedenti, non su una partita personale reale.
- Le Monete non hanno ancora un consumo.

[ADR 0120](../adr/0120-magazzini-superiori-e-squadre-da-dieci-v15.md) · [RC108](RC108_ZECCHE_SUPERIORI.md)
