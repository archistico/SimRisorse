# ADR 0119 — RC108: Zecche superiori e capienza dei Magazzini

**Data:** 29/12/2026
**Stato:** ACCETTATA per la misura; la raccomandazione è **PROPOSTA**, in attesa della decisione dell'utente.

## Contesto

Restava da scegliere come pagare gli edifici più costosi: in blocco, a rate (che richiedono il salvataggio generation 7) o con Magazzini di livello superiore.

## Decisione

1. `E4bHigherMintBenchmark` misura le opzioni in campagne naturali, riusando il motore di RC106/RC107, i cui risultati restano identici.
2. Il gate F1 esegue i 60 casi e richiede che arrivino tutti in fondo; i tempi sono evidenze, non requisiti.

## Raccomandazione proposta

**Magazzino Grande e Avanzato, sbloccati da Logistica I e II.** A parità di ricerca danno circa lo stesso beneficio delle rate, seguono la regola dei tre livelli già nota al giocatore e assegnano un effetto a due tecnologie oggi vuote. Le rate e la generation 7 resterebbero sospese.

Da definire se approvata: costo della ricerca, che nel caso pessimistico misurato annulla gran parte del vantaggio di tempo; addetti (i Magazzini oggi non ne hanno); formato dei salvataggi, che dovrà registrare i nuovi livelli.

**Invariati:** prezzi, GUI, salvataggi generation 6, `MintTen` facoltativo.

[Risultati RC108](../validation/RC108_ZECCHE_SUPERIORI.md)
