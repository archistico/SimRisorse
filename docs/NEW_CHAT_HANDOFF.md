# Handoff unico — SimRisorse RC106 (convalidata, 29/12/2026)

## A che punto siamo

- **Ultima release completamente confermata:** RC106, **1370/1370 test** il 29/12/2026 (Core 248/248, Application 613/613, Infrastructure 262/262, Desktop 247/247), gate F1 completo superato. Baseline precedente RC105 (1360).
- **RC106:** `E4bCurveANaturalBenchmark` (CLI `--benchmark-e4b-curve-a-natural`) paga la Curva A in campagna naturale, in blocco o a rate; prezzi iniettati con il parametro facoltativo `V15ConstructionPricing`, mai usato da Desktop o salvataggi. [risultati RC106](validation/RC106_CURVA_A_NATURALE.md) · [ADR 0117](adr/0117-curva-a-pagata-in-campagna-naturale.md).
- **Secondo hotfix RC105, verificato:** il test RC98 rimuoveva la Fonderia d'oro ma lasciava invariata la capacità nella contabilità escrow. La fixture ora ricalcola `Funding.Capacity` sulla città modificata, richiede che il checkpoint con sola città modificata venga respinto, verifica `MissingPrerequisite` e che i materiali pagati non vengano accreditati o rimborsati. Nessuna modifica al codice applicativo.
- RC105 introduce `E4bV15UnifiedSavePrototype`: da un composito sperimentale **registrato e autorevole** genera un nuovo SQLite con **16 tabelle cittadine native più `unified_campaign` e `unified_receipt`**, senza BLOB di un database annidato. Supporta preventivi e materiali pendenti, verifica le ricevute, legge con staging privato. **Il file è NON autorevole e NON giocabile; nessuna scrittura o promozione.**
- [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md) · [piano RC105](validation/RC105_UNIFIED_SAVE_PROTOTYPE.md) · [stato](CURRENT_STATE.md).

## Regole da non perdere

- GUI v14 canonica / v15 pixel art con filtri settoriali, tooltip Risorse, icone tecnologie e dettagli edificio; edifici bloccati visibili e consultabili.
- Nuove partite: Municipio con 120 Legno lavorato, 80 Pietra, 30 Cibo, **100 Carbone e 2 Matite**; nessun refill ai caricamenti. Ricerca e Depositi alimentari superiore come già implementato.
- `MintTen` Zecca 10 lavoratori per modulo solo opt-in; curva economica A, pagamenti progressivi e schema generation 7 **solo laboratorio**. Salvataggio giocabile rimane generation 6.
- Consegne ZIP complete, **unico `validate.cmd`**, README essenziale con screenshot reali, `.local-cache` esclusa e nessun `MANIFEST_*_SHA256.txt`. Documenti operativi unici.
- Punteggio e classifica locale **dopo** gameplay/bilanciamento; classifica online via API **alla fine**.

## Cosa ci aspetta

1. **RC107:** misurare con lo stesso runner le Zecche Grande e Avanzata (ricerca Industria I/II, 30 e 100 addetti) con la Curva A, in blocco e a rate. Da lì si decide fra rate e Magazzini di livello superiore.
2. Salvataggio unico generation 7 **sospeso** finché le rate non sono confermate; nessun nuovo prezzo o GUI prima della decisione dell'utente.
3. Poi stabilizzazione, punteggio e classifiche secondo [roadmap unica](ROADMAP.md).
