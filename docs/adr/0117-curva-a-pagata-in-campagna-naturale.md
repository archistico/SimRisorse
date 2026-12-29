# ADR 0117 — RC106: Curva A pagata davvero in una campagna naturale

**Data:** 29/12/2026
**Stato:** ACCETTATA per la misura; NON approva i prezzi e NON li attiva nel gioco.

## Contesto

Le curve A/B/C (RC78–RC89) erano solo analitiche: nessuna partita simulata le aveva mai pagate. I pagamenti a rate (RC92–RC105) erano provati soltanto in laboratorio. L'utente ha chiesto di anticipare il bilanciamento rispetto al completamento del salvataggio generation 7.

## Decisione

1. `V15FoodIndustryCampaignSession` accetta un parametro facoltativo `V15ConstructionPricing` (crescita per copia, moltiplicatori di livello, Scuola). Se manca, valgono i prezzi correnti. **Desktop e caricamento dei salvataggi non lo passano mai.**
2. `E4bCurveANaturalBenchmark` gioca da una partita nuova, senza materiali regalati, fino a due Zecche Base da 10 addetti funzionanti insieme. Confronta prezzi correnti, Curva A in blocco e Curva A con rate sulle sole Zecche, ciascuno con 0/1/2/4/8 squadre extra (Taglialegna + Segheria + Tagliapietra).
3. Le rate usano il codice RC94–RC98 (`E4bV15FundingShadow`), non una seconda implementazione.
4. Il gate F1 esegue i 15 casi e richiede che arrivino tutti in fondo. Non impone tempi: sono evidenze, non requisiti.

## Conseguenze

- La Curva A è percorribile fino a due Zecche Base; [risultati](../validation/RC106_CURVA_A_NATURALE.md).
- Per le Zecche **Base** le rate non sono giustificate dal tempo di gioco. Il lavoro su generation 7 resta sospeso finché non si misurano i livelli Grande e Avanzato.
- Il validatore v15 vincola la versione del catalogo a `civil-growth-13`: il catalogo di prova conserva quella stringa e i report identificano i prezzi con il regime. Un'eventuale attivazione richiederà una versione di regole propria.

**Invariati:** prezzi attivi, GUI, salvataggi generation 6, `MintTen` opt-in, dotazione del Municipio.
