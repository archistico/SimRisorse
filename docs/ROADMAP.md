# Roadmap unica — SimRisorse RC108 (convalidata)

**Siamo qui:** RC108 convalidata il 29/12/2026: **1389/1389 test** e gate F1 completo. Il bilanciamento è ora la priorità P1; il salvataggio unico diventa P2 ed è sospeso in attesa della decisione sulle rate.

## P0 — Validazione e stabilità

**RC108: completata il 29/12/2026.** Per ogni incremento usare solo ` .\validate.cmd ` su Windows; confermare tutti i test, zero errori e gate F1 completo, inclusi screenshot. La pulizia `.local-cache` deve conservare l'ultimo run, anche se fallito. Consegnare sempre ZIP completo senza manifest SHA-256.

## P1 — Bilanciamento economico (in corso)

**Fatto:** RC106 ha misurato la Curva A in campagna naturale; **RC107 l'ha attivata nella v15** e ha reso Industria I obbligatoria per la Zecca Base, su decisione dell'utente. [risultati RC107](validation/RC107_CURVA_A_ATTIVA.md). **RC108** ha misurato le Zecche Grande e Avanzata: [risultati](validation/RC108_ZECCHE_SUPERIORI.md). **Da fare (RC109):** decisione dell'utente sulla capienza per la Zecca Avanzata; proposta: Magazzino Grande/Avanzato con Logistica I/II, al posto delle rate ([ADR 0119](adr/0119-misura-zecche-superiori-e-capienza.md)). Poi la scelta su `MintTen` predefinito e un consumo per le Monete.

## P2 — Salvataggio unico e cantieri (sospeso)

Riprende solo se i cantieri a rate vengono confermati dal bilanciamento. **Fatto:** preflight RC104 + prototipo SQLite generation 7 RC105 (tabelle città e deposito nello stesso file, ricevute e identità; nessuna scrittura giocabile). **Da fare:** autorità incorporata nel file, sessioni e revisioni, transazioni città+cantieri+rate, recupero e backup dopo crash, migrazione non distruttiva dal generation 6 e dal composito. Attivazione controllata nei comandi solo quando tutto è verificato. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).

## P3 — Gameplay e GUI

Consolidare filiere, ricerca, abitazioni, popolazione, spedizioni, interfaccia e distribuzione. Conservare la GUI pixel art canonica e i contratti già approvati.

## P4 — Punteggio e classifica locale

**Dopo** bilanciamento e gameplay, definire condizioni di fine partita e formula punti **versionata e verificabile**, poi classifica locale delle partite. [Piano](design/PUNTEGGIO_CLASSIFICA.md).

## P5 — Ultima fase: classifica online via API

Solo alla fine, estendere la classifica locale con API, privacy e validazione lato server dei risultati. Mai accettare punteggi arbitrari del client.
