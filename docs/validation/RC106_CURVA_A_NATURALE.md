# RC106 — Curva A in campagna naturale: risultati

**29/12/2026.** Gate F1 superato, **1370/1370 test** (Core 248, Application 613, Infrastructure 262, Desktop 247). Quindici campagne su quindici completate; due esecuzioni hanno prodotto JSON identici byte per byte.

```powershell
dotnet run --project tools/SimRisorse.Simulation -c Release -- --benchmark-e4b-curve-a-natural --output NUOVA_CARTELLA
```

## Tempo per avere due Zecche Base (20 addetti) in funzione

| Squadre extra | Prezzi correnti | Curva A in blocco | Curva A a rate | Guadagno delle rate | Magazzini: blocco → rate |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 39m 02s | 4h 15m 02s | 4h 06m 02s | 9m (3,5%) | 6 → 2 |
| 1 | 27m 02s | 2h 13m 02s | 2h 08m 02s | 5m (3,8%) | 6 → 2 |
| 2 | 29m 02s | 1h 32m 02s | 1h 30m 02s | 2m (2,2%) | 5 → 2 |
| 4 | 32m 02s | 1h 03m 02s | 1h 02m 02s | 1m (1,6%) | 5 → 2 |
| 8 | 40m 02s | 53m 02s | 52m 02s | 1m (1,9%) | 5 → 1 |

Prima Zecca costruita, Curva A in blocco: 2h 18m, 1h 14m, 54m, 40m e 40m. Le decisioni avvengono ogni 60 secondi: differenze di un minuto equivalgono a un solo intervallo.

## Che cosa ne segue

1. **La Curva A premia l'espansione.** Con 8 squadre si arriva quasi cinque volte prima che senza investire. Ai prezzi correnti oltre una squadra extra si peggiora: l'investimento non si ripaga.
2. **I materiali sono il collo di bottiglia** fino a 4 squadre; con 8 pesa anche la popolazione (1.200 s di attesa).
3. **Per le Zecche Base le rate cambiano poco:** 1–9 minuti e 3–4 Magazzini. Il costo delle Zecche è identico; si risparmiano solo i Magazzini.
4. **La ricerca non serve per la Zecca Base.** Le tecnologie sbloccano soltanto Grande e Avanzato: ai prezzi correnti, con una squadra extra, le due Zecche funzionano prima di Estrazione I. I 3.540 s di attesa ricerca misurati in RC77 dipendevano dall'ordine dello script, non dalle regole.

## Che cosa NON dimostra

- È una strategia dichiarata, non ottimale, e non misura il divertimento.
- **Grande e Avanzata non sono misurate.** Secondo lo studio RC79 il pagamento in blocco richiede 16 e 42 Magazzini. Con crescita 1,08 i soli Magazzini costerebbero circa 3.000 e 30.400 tavole, contro 8.736 e 21.840 per la Zecca: per l'Avanzata il deposito costerebbe più dell'edificio. È lì che le rate, o Magazzini di livello superiore, possono essere necessarie.
- Le Monete non hanno ancora un consumo: lo script ferma la prima squadra dopo le prime Monete per non misurare un deposito pieno.

## Decisioni aperte per l'utente

- La durata voluta per la prima Zecca (oggi 40m–2h 18m con la Curva A).
- Se la Zecca Base debba richiedere una tecnologia.
- Per i livelli superiori: rate, oppure Magazzini Grande/Avanzato.

[ADR 0117](../adr/0117-curva-a-pagata-in-campagna-naturale.md) · [Roadmap](../ROADMAP.md)
