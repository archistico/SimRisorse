# SimRisorse

Gioco gestionale di risorse, popolazione e filiere produttive in **C# / .NET 10**, con interfaccia desktop pixel art. La città cresce costruendo edifici, assegnando lavoratori, sviluppando la ricerca e mantenendo un equilibrio tra produzione, consumi e capacità di stoccaggio.

![Schermata della colonia SimRisorse](docs/screenshots/colonia.png)

*Schermata reale conservata come riferimento visivo. Il layout v15 continua a evolvere: i nuovi filtri Edifici e l'Albero tecnologico sono verificati dai test grafici, ma non sono rappresentati in questa cattura storica.*

### L'interfaccia

| Elenco edifici | Dettaglio della struttura |
| --- | --- |
| ![Elenco delle strutture](docs/screenshots/colonia-elenco.png) | ![Dettaglio di un edificio](docs/screenshots/colonia-dettaglio.png) |

*I due dettagli sono ritagli della schermata precedente, non screenshot indipendenti. Le catture aggiornate di Edifici, Risorse, Scuola e altri pannelli sono prodotte da `validate.cmd` nella cartella delle evidenze dell'ultima esecuzione.*

### Funzioni principali

- **Edifici e filiere:** livelli Base, Grande, Avanzato; filtri per Alimentazione, Estrazione, Industria, Lavorazioni, Logistica, Abitazioni, Civici e Militari. Gli edifici bloccati sono consultabili.
- **Risorse:** produzione, consumo e saldo; tooltip che ripartiscono i flussi per edificio o attività, sempre nel layout a sette colonne.
- **Scuola e tecnologie:** ricercatori, punti ricerca accumulabili e sblocchi mostrati con icone. Alimentazione I/II sblocca anche i Depositi alimentari Grande/Avanzato.
- **Avvio della partita v15:** Municipio con 120 Legno lavorato, 80 Pietra, 30 Cibo, **100 Carbone e 2 Matite**. Le risorse iniziali non vengono riaccreditate ai caricamenti.
- **Progressione e salvataggi:** crescita demografica e salvataggi SQLite. Nelle nuove partite la Zecca lavora con squadre da 10 addetti.
- **Economia v15 (RC107):** costi della **Curva A**; la prima Zecca richiede la tecnologia **Industria I**. Magazzini Grande e Avanzato con **Logistica I e II**.

Il finanziamento progressivo resta **sperimentale**. Il laboratorio usa un database SQLite composito per città, versamenti e ricevute, con backup e ripristino, protezione delle scritture e **identità persistente della campagna (RC103)**, un preflight di migrazione (RC104) e un **prototipo SQLite generation 7 non giocabile (RC105)** con tabelle cittadine e finanziamenti nello stesso file. Questi meccanismi non sono ancora collegati ai salvataggi giocabili.

### Avvio e validazione (Windows, SDK .NET 10)

```powershell
.\run-game.cmd       # Gioca
.\validate.cmd       # Unico comando: build, tutti i test, render, smoke nativo, gate F1 e audit
.\clean.cmd -CacheOnly  # Facoltativo: elimina le vecchie prove locali, non i pacchetti NuGet
```

**L'ultima baseline completamente convalidata è RC109 (1400 test, 29/12/2026).** `validate.cmd` su Windows ha superato **1400 test su 1400** e il gate F1 completo superato (smoke nativo Windows, screenshot, benchmark e audit). Il salvataggio unico generation 7 resta un prototipo non giocabile. Tutte le evidenze dell'ultima esecuzione sono disponibili in `.local-cache/m4/`; `validate.cmd` elimina automaticamente le vecchie cartelle `runs` e `f1-gates`, mantenendo l'ultima esecuzione (anche se fallita). La cache NuGet resta intatta.

Il **punteggio delle partite e la classifica locale** saranno sviluppati dopo il consolidamento del gameplay e del bilanciamento. La **classifica online tramite API** è prevista come una delle ultime funzionalità, non in questa release.

### Documentazione

Parti da **[docs/README.md](docs/README.md)**. I riferimenti correnti sono [stato](docs/CURRENT_STATE.md), [roadmap](docs/ROADMAP.md), [decisioni](docs/AUTHORITY_REGISTRY.md) e [handoff per nuova chat](docs/NEW_CHAT_HANDOFF.md). Le decisioni tecniche sono negli [ADR](docs/adr/README.md), la cronologia nel [CHANGELOG](CHANGELOG.md).

*Licenza:* [LICENSE.txt](LICENSE.txt).
