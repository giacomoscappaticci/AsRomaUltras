# AsRomaUltras

Scaffold full-stack ispirato alla struttura navigabile di `asromaultras.org`, ricostruito con Angular 22.3.4 standalone, Angular Material 22.3.5 e ASP.NET Core .NET 10.

## Struttura progetto

```text
AsRomaUltras.slnx
src/
  AsRomaUltras.Api/            API ASP.NET Core, bootstrap app, config ambienti
  AsRomaUltras.Application/    contratti DTO e interfacce applicative
  AsRomaUltras.Domain/         entita del dominio
  AsRomaUltras.Infrastructure/ EF Core, DbContext, provider DB, seed, servizi mock
tests/
  AsRomaUltras.Api.Tests/      smoke test API e verifica seed/routing base
asromaultras-frontend/         frontend Angular standalone + Angular Material
```

I documenti di lavoro personali elencati nel `.gitignore` sono esclusi dal versionamento.

## Come avviare backend e frontend

### Backend

Da terminale:

```powershell
cd C:\Progetti_Test\AsRomaUltras\src\AsRomaUltras.Api
dotnet run
```

URL sviluppo previsti:

- `http://localhost:5199`
- `https://localhost:7299`

Swagger UI e disponibile in ambiente `Development`:

- [Swagger HTTPS](https://localhost:7299/swagger)
- [Swagger HTTP](http://localhost:5199/swagger)
- [Documento OpenAPI JSON](https://localhost:7299/openapi/v1.json)

Avviando il backend da Visual Studio, il profilo apre direttamente Swagger. Per provare un endpoint, espanderlo, selezionare **Try it out**, compilare gli eventuali parametri o il body JSON e premere **Execute**. Le richieste vengono eseguite sulle API e possono salvare dati nel database di sviluppo, ad esempio per contatti e guestbook.

### Frontend

Requisiti: Node.js `^22.22.3 || ^24.15.0 || ^26.0.0` e npm. Il frontend usa Angular CLI 22.3.2 e TypeScript 6.0.3. Dettagli e comandi di verifica nel [README del frontend](asromaultras-frontend/README.md).

Da terminale:

```powershell
cd C:\Progetti_Test\AsRomaUltras\asromaultras-frontend
npm ci
npm start
```

Il frontend parte su:

- `http://localhost:4200`

Le chiamate `/api/*` vengono proxate verso `http://localhost:5199` tramite [proxy.conf.json](C:/Progetti_Test/AsRomaUltras/asromaultras-frontend/proxy.conf.json).

## Avvio tramite Visual Studio

Impostazione consigliata:

1. Apri `AsRomaUltras.slnx`.
2. Imposta `AsRomaUltras.Api` come startup project backend.
3. Per il frontend usa uno di questi approcci:
   - startup multiplo: `AsRomaUltras.Api` + profilo frontend `npm start`
   - oppure terminale integrato aperto in `asromaultras-frontend` con `npm start`

Note:

- Nel `.csproj` dell'API sono gia impostati `SpaRoot`, `SpaProxyServerUrl` e `SpaProxyLaunchCommand`.
- La configurazione piu stabile, oggi, resta comunque l'avvio separato `dotnet run` + `npm start`.

## Parti mockate

Questa base e volutamente semplice. Sono mockati ma gia persistiti o strutturati:

- contenuti pagina
- sottopagine collegate, ad esempio `/gruppi-ultras/:slug`
- menu e navigation items
- aggiornamenti
- gallerie fotografiche
- partite memorabili
- link directory
- guestbook
- form contatti

Non c'e business logic complessa. L'obiettivo e una base navigabile, estendibile e coerente.

## Dove sostituire placeholder, immagini e loghi

Loghi, icone e immagini fisse possono restare in `asromaultras-frontend/public/assets/`. L'archivio fotografico avra come destinazione **Aruba**, condivisa da sito e futura app mobile tramite il backend .NET. Il servizio preciso (Object Storage S3 o spazio dell'hosting) deve ancora essere confermato prima di implementare il connettore.

Per lo sviluppo iniziale sono previste 5-10 foto di prova. Attualmente le gallerie usano URL e segnaposto locali: l'integrazione con lo storage Aruba non e ancora attiva.

Placeholder frontend locali:

- [hero-stadium.svg](C:/Progetti_Test/AsRomaUltras/asromaultras-frontend/public/assets/placeholders/hero-stadium.svg)
- [gallery-placeholder.svg](C:/Progetti_Test/AsRomaUltras/asromaultras-frontend/public/assets/placeholders/gallery-placeholder.svg)
- [crest-placeholder.svg](C:/Progetti_Test/AsRomaUltras/asromaultras-frontend/public/assets/placeholders/crest-placeholder.svg)

Se vuoi usare asset tuoi:

1. sostituisci i file in `public/assets/placeholders/`
2. oppure aggiorna gli URL seedati in [DevelopmentDataSeeder.cs](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Infrastructure/Seed/DevelopmentDataSeeder.cs)

## Dove aggiungere API reali in futuro

- contratti applicativi: [ISiteContentService.cs](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Application/Abstractions/ISiteContentService.cs)
- implementazione mock attuale: [SiteContentService.cs](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Infrastructure/Services/SiteContentService.cs)
- controller REST: [Controllers](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Api/Controllers)

Punto naturale di evoluzione:

- sostituire le query mockate con logica reale in `Infrastructure`
- aggiungere validazioni piu forti
- introdurre servizi applicativi specifici se il dominio cresce

## SQLite in sviluppo

Configurazione attuale:

- provider: `Sqlite`
- connection string: `Data Source=App_Data/asromaultras-dev.db`

File coinvolti:

- [appsettings.json](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Api/appsettings.json)
- [appsettings.Development.json](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Api/appsettings.Development.json)
- [DependencyInjection.cs](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Infrastructure/DependencyInjection.cs)

In sviluppo l'app:

- esegue le migrations all'avvio
- crea la cartella `App_Data` se manca
- esegue il seed sviluppo
- aggiorna in modo incrementale alcuni contenuti mock se lo schema cresce durante lo sviluppo

## Passaggio a PostgreSQL in produzione

Supporto gia predisposto:

- provider EF Core PostgreSQL nel progetto `Infrastructure`
- `appsettings.Production.json` con `Database:Provider = PostgreSql`
- migrazioni automatiche disabilitate in produzione per evitare applicazioni implicite all'avvio

Passi previsti:

1. imposta la connection string PostgreSQL reale
2. imposta ambiente `Production`
3. genera o valida il set migrations rispetto al provider PostgreSQL prima del primo deploy reale
4. applica migrations su PostgreSQL in modo esplicito
5. sostituisci o adatta il seed sviluppo se non vuoi dati demo in produzione

File coinvolti:

- [appsettings.Production.json](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Api/appsettings.Production.json)
- [DesignTimeAppDbContextFactory.cs](C:/Progetti_Test/AsRomaUltras/src/AsRomaUltras.Infrastructure/Persistence/DesignTimeAppDbContextFactory.cs)

## Tabelle create e scopo

- `SiteSections`: macro-sezioni del sito
- `Pages`: pagine navigabili con slug, route, hero e summary
- `Pages.ParentPageId`: gerarchia semplice padre/figlio per sottosezioni come i gruppi ultras
- `PageBlocks`: blocchi di contenuto riusabili dentro le pagine
- `NavigationMenus`: contenitori logici dei menu
- `NavigationItems`: voci di menu e struttura navigazionale
- `Galleries`: raccolte fotografiche
- `GalleryItems`: singoli elementi delle gallerie
- `Updates`: feed cronologico degli aggiornamenti
- `Matches`: partite memorabili o di rilievo
- `MatchSections`: blocchi narrativi dentro il dettaglio partita
- `LinkGroups`: categorie di link
- `ExternalLinks`: collegamenti esterni
- `ContactInfos`: contenuti pagina contatti
- `ContactMessages`: messaggi inviati dal form mock
- `GuestbookEntries`: messaggi guestbook persistiti

## Routing frontend implementato

- `/`
- `/premessa`
- `/storia-roma`
- `/stagione-corrente`
- `/gruppi-ultras`
- `/gruppi-ultras/:slug`
- `/cronaca`
- `/amici-nemici`
- `/canti`
- `/racconti-interviste`
- `/storia-curva-sud`
- `/derby`
- `/scudetti`
- `/manifesto`
- `/bandiere`
- `/chat`
- `/fotografie`
- `/fotografie/:slug`
- `/partite-memorabili`
- `/partite-memorabili/:slug`
- `/aggiornamenti`
- `/aggiornamenti/:slug`
- `/links`
- `/contatti`
- `/guestbook`

## Mocks ed estensione futura

Il punto giusto per cambiare gradualmente i mock senza rifare l'architettura e:

- mantenere invariati gli endpoint REST
- sostituire il seed demo con dati editoriali veri
- ampliare le entita o aggiungere relazioni in `Domain`
- evolvere le query in `SiteContentService`
- introdurre autenticazione e moderazione solo quando davvero necessarie

## Esito review tecnica

Verifiche completate dopo la review:

- `dotnet build AsRomaUltras.slnx`: ok
- `dotnet test AsRomaUltras.slnx`: ok
- `npm run build`: ok
- verifica runtime backend su `api/site-config`: ok
- verifica runtime pagina figlia `api/pages/cucs`: ok

Correzioni introdotte nella review:

- seed sviluppo reso incrementale, non solo one-shot
- gerarchia pagine aggiunta per rendere coerente `/gruppi-ultras/:slug`
- configurazione database resa piu chiara con sezione `Database`
- migrazioni automatiche disabilitate in produzione
- provider animazioni Angular Material configurato correttamente
