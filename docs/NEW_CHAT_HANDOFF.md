# Handoff unico — SimRisorse RC109 (convalidata, 29/12/2026)

## A che punto siamo

- **Ultima release completamente confermata:** RC109, **1400/1400 test** il 29/12/2026 (Core 248/248, Application 636/636, Infrastructure 262/262, Desktop 254/254), gate F1 completo superato. Baseline precedente RC108 (1389).
- **RC107:** `V15EconomyRules.Active()` = Curva A + Industria I per la Zecca Base, usata da tutta la finestra v15. `V15EconomyRules.Historical()` e le sessioni senza regole esplicite servono solo ai benchmark storici: **nel gioco passare sempre le regole attive**. [ADR 0118](adr/0118-curva-a-attiva-e-ricerca-zecca-base-v15.md) · [risultati](validation/RC107_CURVA_A_ATTIVA.md).
- **RC108:** misurate le Zecche Grande e Avanzata (CLI `--benchmark-e4b-higher-mint`): raggiungibili con le regole attuali; per l'Avanzata servono 40–42 Magazzini. Nessuna regola di gioco cambiata. [risultati RC108](validation/RC108_ZECCHE_SUPERIORI.md).
- **RC109:** nella v15 **Magazzino Grande e Avanzato** (Logistica I/II) e **squadre da 10 per la Zecca nelle nuove partite**, per decisione dell'utente. Salvataggi generation 6 precedenti compatibili. [risultati RC109](validation/RC109_MAGAZZINI_SUPERIORI.md), [ADR 0120](adr/0120-magazzini-superiori-e-squadre-da-dieci-v15.md).
- **RC106:** `E4bCurveANaturalBenchmark` (CLI `--benchmark-e4b-curve-a-natural`) gioca campagne naturali fino a due Zecche Base. [ADR 0117](adr/0117-curva-a-pagata-in-campagna-naturale.md).
- **Secondo hotfix RC105, verificato:** il test RC98 rimuoveva la Fonderia d'oro ma lasciava invariata la capacità nella contabilità escrow. La fixture ora ricalcola `Funding.Capacity` sulla città modificata, richiede che il checkpoint con sola città modificata venga respinto, verifica `MissingPrerequisite` e che i materiali pagati non vengano accreditati o rimborsati. Nessuna modifica al codice applicativo.
- RC105 introduce `E4bV15UnifiedSavePrototype`: da un composito sperimentale **registrato e autorevole** genera un nuovo SQLite con **16 tabelle cittadine native più `unified_campaign` e `unified_receipt`**, senza BLOB di un database annidato. Supporta preventivi e materiali pendenti, verifica le ricevute, legge con staging privato. **Il file è NON autorevole e NON giocabile; nessuna scrittura o promozione.**
- [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md) · [piano RC105](validation/RC105_UNIFIED_SAVE_PROTOTYPE.md) · [stato](CURRENT_STATE.md).

## Regole da non perdere

- GUI v14 canonica / v15 pixel art con filtri settoriali, tooltip Risorse, icone tecnologie e dettagli edificio; edifici bloccati visibili e consultabili.
- Nuove partite: Municipio con 120 Legno lavorato, 80 Pietra, 30 Cibo, **100 Carbone e 2 Matite**; nessun refill ai caricamenti. Ricerca e Depositi alimentari superiore come già implementato.
- `MintTen` (Zecca 10 lavoratori per modulo) **predefinito nelle nuove partite v15**, le vecchie mantengono la propria regola; Magazzini superiori solo in `V15EconomyRules.Active()`; **Curva A attiva nella v15**; pagamenti progressivi e schema generation 7 **solo laboratorio**. Salvataggio giocabile rimane generation 6.
- Consegne ZIP complete, **unico `validate.cmd`**, README essenziale con screenshot reali, `.local-cache` esclusa e nessun `MANIFEST_*_SHA256.txt`. Documenti operativi unici.
- Punteggio e classifica locale **dopo** gameplay/bilanciamento; classifica online via API **alla fine**.

## Cosa ci aspetta

1. **RC110 (proposta):** dare un consumo alle Monete, che oggi si accumulano senza uso; serve una decisione dell'utente su quale.
2. Salvataggio unico generation 7 **sospeso**, perché le rate non entrano nel gioco (ADR 0120); nessun altro cambio di prezzi o GUI prima della decisione dell'utente.
3. Poi stabilizzazione, punteggio e classifiche secondo [roadmap unica](ROADMAP.md).
