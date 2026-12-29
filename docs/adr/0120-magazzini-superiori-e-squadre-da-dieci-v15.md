# ADR 0120 — RC109: Magazzini superiori e squadre da 10 predefinite nella v15

**Data:** 29/12/2026
**Stato:** ACCETTATA. L'utente ha scelto «Magazzini superiori» e «10 nelle nuove partite».

## Decisione

1. **Magazzino Grande** (1.500 unità per risorsa, 260 Legno lavorato + 156 Pietra) richiede **Logistica I**. **Magazzino Avanzato** (5.000 unità, 650 + 390) richiede **Logistica I e II**. Sono 3× e 10× la capienza del Base a 2,6× e 6,5× il prezzo, come gli altri livelli. Nessun addetto.
2. I tre livelli **condividono il prezzo progressivo** (+8% per ogni Magazzino acquistato, di qualunque livello). Si comprano direttamente, senza miglioramento da un livello all'altro, come i Depositi alimentari.
3. Logistica I e II diventano acquistabili **nella sola v15**, ai costi già previsti: 120 e 360 punti.
4. Le **nuove colonie v15** usano `MintTen`: 10 addetti per la Zecca Base, 30 per la Grande, 100 per l'Avanzata. Una squadra incompleta non produce.
5. **Le rate non entrano nel gioco**; il lavoro su generation 7 resta sospeso.

## Salvataggi esistenti

Il formato resta **generation 6**, senza nuove tabelle. Un salvataggio precedente non ha le righe dei nuovi Magazzini: vengono lette come zero e scritte al salvataggio successivo. Se ne manca solo una parte, il file è rifiutato come incoerente. La partita **mantiene la regola degli addetti con cui è nata**. Un salvataggio scritto da RC109 non si apre con versioni precedenti del gioco.

## Conseguenze

- Supera la parte «opt-in» di ADR 0089 per le nuove partite v15 e chiude la proposta di ADR 0119.
- v14, prezzi storici e benchmark pubblicati invariati: i Magazzini superiori esistono solo nel catalogo di `V15EconomyRules.Active()`.

[Risultati RC109](../validation/RC109_MAGAZZINI_SUPERIORI.md)
