# Stato corrente — SimRisorse RC105 (convalidata)

**29/12/2026. Ultima baseline completamente confermata: RC105 (1360 test).** `validate.cmd` su Windows: compilazione senza errori né avvisi, **1360/1360 test superati** (Core 248/248, Application 603/603, Infrastructure 262/262, Desktop 247/247) e gate F1 completo superato (smoke nativo Windows, screenshot, benchmark e audit). Il secondo hotfix della fixture RC98 è quindi verificato e RC96–RC105 sono convalidate cumulativamente.

## A che punto siamo

- RC95–RC104: laboratorio con salvataggio composito, cantieri, ricevute, backup, identità, registro di autorità e preflight del ramo attivo.
- **RC105:** nuovo prototipo **SQLite generation 7**, con **tabelle cittadine v15 reali e tabelle finanziarie nello stesso database**, identità e ricevute. Migrazione solo da composito autorevole; supporto a cantieri aperti. **Non diventa il salvataggio attivo** e il loader del gioco continua a utilizzare generation 6. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).
- Punteggio e classifica locale pianificati dopo il gameplay stabile; **classifica online tramite API soltanto alla fine**.

## Cosa ci aspetta

1. **Validazione Windows: completata il 29/12/2026** (1360/1360 test e gate F1). Rieseguire ` .\validate.cmd ` a ogni nuovo incremento.
2. **RC106+:** autorità nel nuovo formato, transazioni uniche di partita/cantiere/ricevuta, concorrenza, backup e ripristino resistenti alle interruzioni; solo dopo integrazione nei comandi e GUI.
3. Bilanciamento naturale della curva A e squadre Zecca; poi punteggio e classifica locale, in ultima fase classifica online.

**Invariati:** GUI pixel art approvata, Municipio 100 Carbone + 2 Matite all'avvio, Depositi alimentari superiori, `MintTen` opt-in, prezzi correnti, salvataggi generation 6, README con screenshot autentici, documentazione unica, nessun manifest o `.local-cache` nello ZIP.

[Roadmap](ROADMAP.md) · [Decisioni](AUTHORITY_REGISTRY.md) · [Handoff](NEW_CHAT_HANDOFF.md) · [Piano RC105](validation/RC105_UNIFIED_SAVE_PROTOTYPE.md).
