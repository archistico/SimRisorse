# Roadmap unica — SimRisorse RC106 (convalidata)

**Siamo qui:** RC106 convalidata il 29/12/2026: **1370/1370 test** e gate F1 completo. Il bilanciamento è ora la priorità P1; il salvataggio unico diventa P2 ed è sospeso in attesa della decisione sulle rate.

## P0 — Validazione e stabilità

**RC106: completata il 29/12/2026.** Per ogni incremento usare solo ` .\validate.cmd ` su Windows; confermare tutti i test, zero errori e gate F1 completo, inclusi screenshot. La pulizia `.local-cache` deve conservare l'ultimo run, anche se fallito. Consegnare sempre ZIP completo senza manifest SHA-256.

## P1 — Bilanciamento economico (in corso)

**Fatto (RC106):** Curva A percorribile fino a due Zecche Base da 10 addetti, con partenza nuova e senza materiali regalati; per la Base le rate incidono poco. [risultati RC106](validation/RC106_CURVA_A_NATURALE.md). **Da fare:** **RC107:** misurare con lo stesso runner le Zecche Grande e Avanzata (ricerca Industria I/II, 30 e 100 addetti) con la Curva A, in blocco e a rate. Da lì si decide fra rate e Magazzini di livello superiore. Poi scelta della durata obiettivo e attivazione opt-in, senza cambiare prezzi predefiniti in anticipo.

## P2 — Salvataggio unico e cantieri (sospeso)

Riprende solo se i cantieri a rate vengono confermati dal bilanciamento. **Fatto:** preflight RC104 + prototipo SQLite generation 7 RC105 (tabelle città e deposito nello stesso file, ricevute e identità; nessuna scrittura giocabile). **Da fare:** autorità incorporata nel file, sessioni e revisioni, transazioni città+cantieri+rate, recupero e backup dopo crash, migrazione non distruttiva dal generation 6 e dal composito. Attivazione controllata nei comandi solo quando tutto è verificato. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).

## P3 — Gameplay e GUI

Consolidare filiere, ricerca, abitazioni, popolazione, spedizioni, interfaccia e distribuzione. Conservare la GUI pixel art canonica e i contratti già approvati.

## P4 — Punteggio e classifica locale

**Dopo** bilanciamento e gameplay, definire condizioni di fine partita e formula punti **versionata e verificabile**, poi classifica locale delle partite. [Piano](design/PUNTEGGIO_CLASSIFICA.md).

## P5 — Ultima fase: classifica online via API

Solo alla fine, estendere la classifica locale con API, privacy e validazione lato server dei risultati. Mai accettare punteggi arbitrari del client.
