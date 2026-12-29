# ADR 0118 — RC107: Curva A attiva nella v15 e Industria I per la Zecca Base

**Data:** 29/12/2026
**Stato:** ACCETTATA. Decisione esplicita dell'utente: «curva A va bene, zecca base deve richiedere la tecnologia Industria I».

## Decisione

1. **La Curva A è il listino della v15 giocabile**, per tutti gli edifici acquistabili e per la Scuola:
   - ogni copia costa **1,08** volte la precedente (prima 1,15);
   - Grande ×2,6 e Avanzato ×6,5, invariati;
   - il prezzo iniziale è quello storico moltiplicato per la fase della filiera: ×16 Zecca e Forgia; ×8 Fonderie; ×4 Miniere; ×2 Mulino, Forno, Casa grande, Scuola ed edifici alimentari v15; ×1 gli altri.
2. **La Zecca Base richiede Industria I** (che richiede Estrazione I). Le altre famiglie Base non richiedono ricerca.
3. `V15EconomyRules.Active()` è la fonte unica: sessione, preventivi, requisiti e testi della finestra v15 usano la stessa istanza.
4. `V15EconomyRules.Historical()` conserva i prezzi precedenti solo per i benchmark già pubblicati. Una `V15FoodIndustryCampaignSession` creata senza regole esplicite usa quelli storici: **ogni nuovo codice di gioco deve passare le regole attive.**
5. Se il prezzo supera la capienza della città, il dettaglio dell'edificio lo dice e suggerisce altri Magazzini.

## Salvataggi esistenti

I prezzi non sono salvati e il formato resta **generation 6**. Una partita v15 già iniziata mantiene edifici, scorte, ricerche e contatori; da ora paga i nuovi prezzi. **Chi possiede già Zecche senza Industria I le conserva e può usarle**; la ricerca serve solo per costruirne altre. Il validatore, di proposito, non controlla la ricerca del livello Base. La versione del catalogo resta `civil-growth-13`, perché il validatore la richiede e ricette, capienze e prerequisiti non cambiano.

## Conseguenze

- Supera ADR 0117 dove dichiara la Curva A non attiva, e il «non approvata» di ADR 0104 e 0115 per i soli prezzi.
- **Restano non attivi:** pagamenti a rate, generation 7, `MintTen` predefinito.
- La v14 mantiene prezzi e sblocchi propri.

[Risultati RC107](../validation/RC107_CURVA_A_ATTIVA.md)
