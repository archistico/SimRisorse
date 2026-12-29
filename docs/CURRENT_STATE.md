# Stato corrente — SimRisorse RC109 (convalidata)

**29/12/2026. Ultima baseline completamente confermata: RC109 (1400 test).** `validate.cmd` su Windows: compilazione senza errori né avvisi, **1400/1400 test superati** (Core 248/248, Application 636/636, Infrastructure 262/262, Desktop 254/254) e gate F1 completo superato (smoke nativo, screenshot, benchmark e audit). Baseline precedente: RC108 (1389).

## A che punto siamo

- RC95–RC104: laboratorio con salvataggio composito, cantieri, ricevute, backup, identità, registro di autorità e preflight del ramo attivo.
- **RC105:** nuovo prototipo **SQLite generation 7**, con **tabelle cittadine v15 reali e tabelle finanziarie nello stesso database**, identità e ricevute. Migrazione solo da composito autorevole; supporto a cantieri aperti. **Non diventa il salvataggio attivo** e il loader del gioco continua a utilizzare generation 6. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).
- **RC106:** il bilanciamento (P2) è stato **anticipato** rispetto al salvataggio unico. Prima campagna naturale che paga davvero la Curva A: due Zecche Base in 53m–4h 15m; le rate fanno guadagnare solo 1–9 minuti. [risultati RC106](validation/RC106_CURVA_A_NATURALE.md), [ADR 0117](adr/0117-curva-a-pagata-in-campagna-naturale.md).
- **RC107:** **Curva A attiva nella v15 giocabile** e **Industria I obbligatoria per la Zecca Base**, per decisione dell'utente. Prima Zecca simulata in 42m–2h 18m con 2 ricercatori. Salvataggi generation 6 compatibili, v14 invariata. [risultati RC107](validation/RC107_CURVA_A_ATTIVA.md), [ADR 0118](adr/0118-curva-a-attiva-e-ricerca-zecca-base-v15.md).
- **RC108:** misurate le Zecche Grande e Avanzata (CLI `--benchmark-e4b-higher-mint`): raggiungibili con le regole attuali; per l'Avanzata servono 40–42 Magazzini. Nessuna regola di gioco cambiata. [risultati RC108](validation/RC108_ZECCHE_SUPERIORI.md).
- **RC109:** nella v15 **Magazzino Grande e Avanzato** (Logistica I/II) e **squadre da 10 per la Zecca nelle nuove partite**, per decisione dell'utente. Salvataggi generation 6 precedenti compatibili. [risultati RC109](validation/RC109_MAGAZZINI_SUPERIORI.md), [ADR 0120](adr/0120-magazzini-superiori-e-squadre-da-dieci-v15.md).
- Punteggio e classifica locale pianificati dopo il gameplay stabile; **classifica online tramite API soltanto alla fine**.

## Cosa ci aspetta

1. **RC110 (proposta):** dare un consumo alle Monete, che oggi si accumulano senza uso; serve una decisione dell'utente su quale.
2. Provare una partita reale con le nuove regole e raccogliere le impressioni sui tempi.
3. Salvataggio unico generation 7 (**sospeso**): autorità, transazioni, concorrenza e recupero, solo se serviranno di nuovo cantieri a rate. Poi punteggio e classifica locale; in ultima fase classifica online.

**Invariati:** GUI pixel art approvata, Municipio 100 Carbone + 2 Matite all'avvio, Depositi alimentari superiori, regola degli addetti nelle partite già salvate, prezzi v14, salvataggi generation 6, README con screenshot autentici, documentazione unica, nessun manifest o `.local-cache` nello ZIP.

[Roadmap](ROADMAP.md) · [Decisioni](AUTHORITY_REGISTRY.md) · [Handoff](NEW_CHAT_HANDOFF.md) · [Piano RC105](validation/RC105_UNIFIED_SAVE_PROTOTYPE.md).
