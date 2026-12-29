# RC107 — Curva A attiva e Industria I per la Zecca Base

**29/12/2026.** Gate F1 superato, **1379/1379 test** (Core 248, Application 619, Infrastructure 262, Desktop 250). Venticinque campagne su venticinque completate, da partita nuova e senza materiali regalati.

```powershell
dotnet run --project tools/SimRisorse.Simulation -c Release -- --benchmark-e4b-curve-a-natural --output NUOVA_CARTELLA
```

## Tempo per avere due Zecche Base (20 addetti) in funzione

| Squadre extra | Prezzi storici, 2 ricercatori | Attivi, 1 ricercatore | Attivi, 2 ricercatori | Attivi, 4 ricercatori | A rate, 2 ricercatori (laboratorio) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 39m 02s | 4h 15m 02s | 4h 15m 02s | 4h 20m 02s | 4h 06m 02s |
| 1 | 29m 02s | 2h 19m 02s | 2h 13m 02s | 2h 17m 02s | 2h 09m 02s |
| 2 | 30m 02s | 1h 53m 02s | 1h 33m 02s | 1h 37m 02s | 1h 31m 02s |
| 4 | 34m 02s | 1h 34m 02s | 1h 06m 02s | 1h 10m 02s | 1h 05m 02s |
| 8 | 41m 02s | 1h 23m 02s | 55m 02s | 59m 02s | 54m 02s |

Prima Zecca con le regole attive e 2 ricercatori: 2h 18m, 1h 15m, 55m, 43m, 42m. Industria I arriva dopo 66 minuti con 1 ricercatore, 38 con 2, 31 con 4.

## Che cosa ne segue

1. **La ricerca ora conta.** Chi investe in produzione ma tiene un solo ricercatore aspetta fino a 38 minuti fermo su Industria I. Senza squadre extra il limite restano i materiali.
2. **Due ricercatori convengono; quattro no**, in questo traguardo: la seconda Scuola e le iscrizioni costano più del tempo guadagnato. Può cambiare con Industria II.
3. **Le rate restano marginali per la Zecca Base:** 1–9 minuti.

## Limiti

- È una strategia dichiarata, non ottimale; decide ogni 60 secondi.
- Le campagne usano `MintTen` (10 addetti per Zecca), che nel gioco è ancora facoltativo: in una partita normale la Zecca lavora con meno addetti e l'attesa di popolazione è minore.
- I tempi non sono confrontabili al minuto con [RC106](RC106_CURVA_A_NATURALE.md). Lo script ora usa 2 ricercatori, avvia insieme le due squadre delle Zecche e costruisce Case grandi solo con un Forno attivo. Le ultime due correzioni eliminano stalli dello script, non del gioco: Case grandi vuote per mancanza di Pane e deposito Monete pieno, dato che le Monete non hanno ancora un consumo.
- Zecche Grande e Avanzata **non misurate**: [roadmap](../ROADMAP.md).

[ADR 0118](../adr/0118-curva-a-attiva-e-ricerca-zecca-base-v15.md)
