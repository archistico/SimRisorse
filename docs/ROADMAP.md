# Roadmap unica — SimRisorse RC105 (convalidata)

**Siamo qui:** RC105 convalidata il 29/12/2026 e nuova baseline: **1360/1360 test** e gate F1 completo superato (smoke nativo Windows, screenshot, benchmark e audit). Baseline precedente: RC95 (1245 test).

## P0 — Validazione e stabilità

**RC105: completata il 29/12/2026.** Per ogni incremento usare solo ` .\validate.cmd ` su Windows; confermare tutti i test, zero errori e gate F1 completo, inclusi screenshot. La pulizia `.local-cache` deve conservare l'ultimo run, anche se fallito. Consegnare sempre ZIP completo senza manifest SHA-256.

## P1 — Salvataggio unico e cantieri

**Fatto:** preflight RC104 + prototipo SQLite generation 7 RC105 (tabelle città e deposito nello stesso file, ricevute e identità; nessuna scrittura giocabile). **Da fare:** autorità incorporata nel file, sessioni e revisioni, transazioni città+cantieri+rate, recupero e backup dopo crash, migrazione non distruttiva dal generation 6 e dal composito. Attivazione controllata nei comandi solo quando tutto è verificato. [ADR 0116](adr/0116-prototipo-sqlite-generation7-citta-e-cantieri.md).

## P2 — Bilanciamento economico

Provare con il clock vero, senza risorse sintetiche: Scuola → Estrazione I → Carbone → filiere → Zecca, seconda Zecca, lavoratori, capienza e rate. Valutare curva A opt-in, senza cambiare prezzi predefiniti in anticipo.

## P3 — Gameplay e GUI

Consolidare filiere, ricerca, abitazioni, popolazione, spedizioni, interfaccia e distribuzione. Conservare la GUI pixel art canonica e i contratti già approvati.

## P4 — Punteggio e classifica locale

**Dopo** bilanciamento e gameplay, definire condizioni di fine partita e formula punti **versionata e verificabile**, poi classifica locale delle partite. [Piano](design/PUNTEGGIO_CLASSIFICA.md).

## P5 — Ultima fase: classifica online via API

Solo alla fine, estendere la classifica locale con API, privacy e validazione lato server dei risultati. Mai accettare punteggi arbitrari del client.
