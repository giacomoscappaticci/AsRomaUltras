# Istruzioni per il repository

<!-- postman-cli:installation:start -->
Postman CLI is installed on this device, and can be used for API Engineering work.
<!-- postman-cli:installation:end -->

## Aggiornamento del README

- Ogni modifica al codice, alla configurazione, alle dipendenze o al comportamento dell'applicazione deve essere accompagnata dall'aggiornamento del `README.md` alla radice del repository per le informazioni essenziali interessate.
- Mantieni la struttura, lo scopo e il livello di dettaglio attuali del README: una panoramica pratica del progetto, non un'enciclopedia o una documentazione esaustiva.
- Includi solo cio che serve a comprendere, avviare, configurare, usare o verificare il progetto: funzionalita rilevanti, requisiti, versioni, comandi e cambiamenti operativi fondamentali.
- Aggiorna le sezioni esistenti quando possibile. Evita cronologie degli interventi, dettagli interni superflui e ripetizioni; rimanda a documenti dedicati quando sono necessari approfondimenti.
- Quando vengono creati commit o pull request, includi l'aggiornamento del README insieme alle modifiche applicative, in modo che siano pubblicati insieme anche su GitHub.

## Storage di immagini e fotografie

- Per questo progetto il fornitore di destinazione per l'archivio fotografico e Aruba. Sito web e futura app mobile devono usare lo stesso archivio, con accesso allo storage isolato nel backend .NET.
- Il servizio Aruba esatto non e ancora noto: prima di implementare il connettore verifica se il cliente usa Cloud Object Storage compatibile S3, spazio dell'hosting o un altro prodotto Aruba. Il solo nome del fornitore non determina il protocollo.
- Durante lo sviluppo iniziale sono sufficienti 5-10 fotografie di prova. Mantieni le fotografie d'archivio separate dalle risorse fisse del frontend e dai pacchetti dell'app mobile.
- Conserva gli originali; le eventuali copie derivate servono solo per adattare dimensioni e risoluzione alla visualizzazione. Non introdurre elaborazioni grafiche ulteriori senza richiesta.
