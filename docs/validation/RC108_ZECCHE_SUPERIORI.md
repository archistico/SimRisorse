# RC108 — Zecche Grande e Avanzata: blocco, rate o Magazzini superiori

**29/12/2026.** Gate F1 superato, **1389/1389 test** (Core 248, Application 629, Infrastructure 262, Desktop 250). Sessanta campagne su sessanta completate; due esecuzioni hanno prodotto JSON identici. **Nessuna regola di gioco modificata.**

```powershell
dotnet run --project tools/SimRisorse.Simulation -c Release -- --benchmark-e4b-higher-mint --output NUOVA_CARTELLA
```

Traguardo: **una** Zecca del livello indicato, comprata direttamente e a pieno regime (30 o 100 addetti), da partita nuova, con i prezzi attivi e 2 ricercatori. Miniere e Fonderie danno esattamente il flusso che la Zecca consuma. Per ogni casella è riportato il taglio di Miniere e Fonderie più veloce.

## Tempo fino al pieno regime

| Zecca | Squadre extra | In blocco (gioco attuale) | A rate | Magazzini superiori, senza ricerca | Magazzini superiori, con ricerca |
| --- | ---: | ---: | ---: | ---: | ---: |
| Grande | 4 | 1h 25m | 1h 19m | 1h 20m | 1h 39m |
| Grande | 8 | 1h 05m | 1h 02m | 1h 03m | 1h 16m |
| Grande | 16 | 1h 03m | 1h 02m | 1h 02m | 1h 04m |
| Avanzata | 4 | 4h 56m | 3h 19m | 3h 27m | 4h 19m |
| Avanzata | 8 | 3h 01m | 2h 11m | 2h 14m | 2h 53m |
| Avanzata | 16 | 2h 05m | 1h 43m | 1h 41m | 2h 13m |

## Magazzini, con 8 squadre extra e Miniere/Fonderie Grandi

| Zecca | Opzione | Magazzini | Legno lavorato speso in Magazzini | Legno lavorato totale |
| --- | --- | ---: | ---: | ---: |
| Grande | In blocco | 15 | 2.720 | 22.391 |
| Grande | A rate | 7 | 894 | 20.565 |
| Grande | Magazzini Grandi | 5 | 1.527 | 21.198 |
| Avanzata | In blocco | 41 | 28.096 | 83.630 |
| Avanzata | A rate | 8 | 1.066 | 56.600 |
| Avanzata | Magazzini Avanzati | 5 | 3.815 | 59.349 |

## Che cosa ne segue

1. **Il gioco attuale non si blocca:** entrambe le Zecche sono raggiungibili pagando in blocco.
2. **Zecca Grande: non serve cambiare nulla.** Le alternative fanno guadagnare al massimo 6 minuti.
3. **Zecca Avanzata: il problema è reale.** Servono 40–42 Magazzini, che assorbono circa un terzo del Legno lavorato. Senza ricerca aggiuntiva, le alternative risparmiano da 22 minuti a 1h 37m.
4. **Senza contare la ricerca, Magazzini superiori e rate si equivalgono** (differenza massima di 8 minuti). La ricerca può ridurre o annullare il vantaggio di tempo dei Magazzini superiori, non quello di materiali: il suo costo va calibrato.

## Limiti

- Script dichiarati, non strategie ottimali; decisioni ogni 60 secondi. Le rate richiedono fino a 74 versamenti, uno al minuto: a mano sarebbe scomodo.
- **I Magazzini superiori sono ipotetici:** Grande = 3× capienza a 2,6× prezzo, Avanzato = 10× a 6,5×, come per gli altri edifici.
- «Con ricerca» è il caso **pessimistico**: nessun Magazzino finché non sono acquistate Logistica I (120 punti) e, per l'Avanzata, anche Logistica II (360). In partita si costruirebbero intanto Magazzini Base. Logistica non ha ancora effetti nel gioco, quindi la misura usa come segnaposto Lavorazioni I/II con i costi di Logistica.
- `MintTen` attivo (10 addetti per modulo), nel gioco ancora facoltativo.
- Il percorso Base → Grande → Avanzata con miglioramenti non è misurato.

[ADR 0119](../adr/0119-misura-zecche-superiori-e-capienza.md) · [RC107](RC107_CURVA_A_ATTIVA.md)
