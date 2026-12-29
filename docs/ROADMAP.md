# Roadmap unica — SimRisorse RC109 (convalidata)

**Siamo qui:** RC109 convalidata il 29/12/2026: **1400/1400 test** e gate F1 completo. Il bilanciamento è ora la priorità P1; il salvataggio unico diventa P2 ed è sospeso: le rate non entrano nel gioco (ADR 0120).

## P0 — Validazione e stabilità

**RC109: completata il 29/12/2026.** Per ogni incremento usare solo ` .\validate.cmd ` su Windows; confermare tutti i test, zero errori e gate F1 completo, inclusi screenshot. La pulizia `.local-cache` deve conservare l'ultimo run, anche se fallito. Consegnare sempre ZIP completo senza manifest SHA-256.

## P1 — Bilanciamento economico (in corso)

**Fatto:** RC106 ha misurato la Curva A in campagna naturale; **RC107 l'ha attivata nella v15** e ha reso Industria I obbligatoria per la Zecca Base, su decisione dell'utente. [risultati RC107](validation/RC107_CURVA_A_ATTIVA.md). **RC108** ha misurato le Zecche Grande e Avanzata: [risultati](validation/RC108_ZECCHE_SUPERIORI.md). **RC109** ha aggiunto alla v15 i Magazzini Grande e Avanzato con Logistica I/II e le squadre da 10 per la Zecca nelle nuove partite: [risultati](validation/RC109_MAGAZZINI_SUPERIORI.md). **Da fare (RC110, proposta):** un consumo per le Monete, da decidere con l'utente.

## P2 — Salvataggio unico e cantieri (sospeso)

Le rate non entrano nel gioco (ADR 0120): riprende solo se servirà per altri motivi. **Fatto:** preflight RC104 + prototipo SQLite generation 7 RC105 (tabelle città e deposito nello stesso file, ricevute e identità; nessuna scrittura giocabile). **Da fare:** autorità incorporata nel file, sessioni e revisioni, transazioni città+cantieri+rate, recupero e backup dopo crash, migrazione non distruttiva dal generation 6 e dal composito. Attivazione controllata nei comandi solo quando tutto è verificato. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).

## P3 — Gameplay e GUI

Consolidare filiere, ricerca, abitazioni, popolazione, spedizioni, interfaccia e distribuzione. Conservare la GUI pixel art canonica e i contratti già approvati.

## P4 — Punteggio e classifica locale

**Dopo** bilanciamento e gameplay, definire condizioni di fine partita e formula punti **versionata e verificabile**, poi classifica locale delle partite. [Piano](design/PUNTEGGIO_CLASSIFICA.md).

## P5 — Ultima fase: classifica online via API

Solo alla fine, estendere la classifica locale con API, privacy e validazione lato server dei risultati. Mai accettare punteggi arbitrari del client.
