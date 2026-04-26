using AsRomaUltras.Domain.Entities;
using AsRomaUltras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AsRomaUltras.Infrastructure.Seed;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Pages.AnyAsync(cancellationToken))
        {
            await SeedInitialContentAsync(dbContext, cancellationToken);
        }

        await EnsureIncrementalContentAsync(dbContext, cancellationToken);
    }

    private static async Task SeedInitialContentAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {

        var sections = new[]
        {
            new SiteSection { Slug = "home", Name = "Home", Description = "Panoramica generale del sito", SortOrder = 1 },
            new SiteSection { Slug = "storia", Name = "Storia e memoria", Description = "Pagine editoriali e storiche", SortOrder = 2 },
            new SiteSection { Slug = "archivi", Name = "Archivi", Description = "Aggiornamenti, gallerie e partite", SortOrder = 3 },
            new SiteSection { Slug = "community", Name = "Community", Description = "Contatti, chat e guestbook", SortOrder = 4 }
        };

        dbContext.SiteSections.AddRange(sections);

        var historySection = sections.Single(x => x.Slug == "storia");
        var archiveSection = sections.Single(x => x.Slug == "archivi");
        var communitySection = sections.Single(x => x.Slug == "community");
        var homeSection = sections.Single(x => x.Slug == "home");

        var pages = new[]
        {
            CreatePage("home", "/", "Pagina iniziale", "Ingresso principale con accesso rapido alle sezioni chiave del sito.", "Archivio romanista, memoria ultras, struttura moderna", "Questa homepage riprende l'impianto narrativo del sito storico e lo traduce in una shell moderna con card, navigazione rapida e contenuti in evidenza.", homeSection, 1,
                Block("feature", "Memoria storica", "Raccolte testuali e fotografiche", "La base iniziale ospita pagine di contesto, archivi navigabili e schede di contenuto pronte a crescere con dati reali.", "Contenuti persistiti via SQLite in sviluppo", "/assets/placeholders/hero-stadium.svg", 1),
                Block("feature", "Navigazione fedele", "Sezioni e gerarchie ispirate all'originale", "Le sezioni principali restano riconoscibili: storia, gruppi, fotografie, partite, aggiornamenti, guestbook e contatti.", "Routing Angular strutturato per estensioni future", "/assets/placeholders/crest-placeholder.svg", 2)),
            CreatePage("premessa", "/premessa", "Premessa", "Origine del progetto e taglio enciclopedico del sito.", "Perché questo archivio esiste", "Una pagina introduttiva che spiega il taglio storico, documentale e comunitario del progetto.", historySection, 2,
                Block("text", "Una memoria da preservare", "Origine e motivazione", "Il progetto nasce per raccogliere testimonianze, ricordi e materiali dedicati alla Roma e alla sua curva. In questa versione i contenuti restano mockati ma il modello dati è già pronto per articoli, blocchi e aggiornamenti reali.", "Testi sostituibili dal database", "/assets/placeholders/gallery-placeholder.svg", 1),
                Block("quote", "Linea editoriale", "Tono editoriale", "Taglio narrativo, archivistico e fortemente orientato alla consultazione, con una presentazione più leggibile e accessibile rispetto all'impianto originale.", "UI modernizzata con Angular Material", "/assets/placeholders/crest-placeholder.svg", 2)),
            CreatePage("storia-roma", "/storia-roma", "La storia dell'A.S. Roma", "Percorso sintetico sulla storia sportiva e simbolica del club.", "La storia del club come dorsale del sito", "Questa sezione raccoglie materiale storico, contesto e riferimenti da ampliare in seguito con cronologie e focus dedicati.", historySection, 3,
                Block("text", "Dalle origini alla memoria contemporanea", "Sintesi storica", "La pagina è predisposta per ospitare cronologie, personaggi, immagini e collegamenti ad archivi stagionali o tematici.", "Spazio per timeline future", "/assets/placeholders/hero-stadium.svg", 1)),
            CreatePage("stagione-corrente", "/stagione-corrente", "La stagione in corso", "Raccolta di contenuti sulla stagione attuale, partite e cronache recenti.", "Una stagione raccontata per nodi", "La pagina funge da indice dinamico verso aggiornamenti, partite e resoconti recenti.", archiveSection, 4,
                Block("feature", "Aggiornamenti rapidi", "Ultime pubblicazioni", "Il frontend può mostrare card e teaser verso i contenuti più recenti salvati nel database di sviluppo.", "Endpoint dedicati a updates e matches", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreatePage("gruppi-ultras", "/gruppi-ultras", "I gruppi ultras", "Indice introduttivo sui gruppi e sulla loro evoluzione.", "Mappa introduttiva dei gruppi", "La pagina elenca gruppi, cicli storici e riferimenti visuali, lasciando aperta la possibilità di aggiungere dettagli per singolo gruppo.", historySection, 5,
                Block("text", "Una struttura pronta a crescere", "Schede future", "Per il primo scaffold questa sezione è una pagina contenuto. In futuro può diventare un archivio con schede dedicate e relazioni con gallerie e partite.", "Slug dedicati già supportabili", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreatePage("cronaca", "/cronaca", "La cronaca ne parla", "Raccolta editoriale di articoli, resoconti e citazioni.", "Cronache e rassegna", "Pagina predisposta per ospitare materiali di rassegna e commento, con layout coerente alle altre pagine testuali.", archiveSection, 6,
                Block("text", "Una sezione da alimentare", "Archivio aperto", "L'impianto consente di collegare in futuro fonti, articoli e note interne senza ristrutturare il routing o il database.", "Riutilizza Page e PageBlock", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreatePage("amici-nemici", "/amici-nemici", "Amici e nemici", "Pagina editoriale dedicata a relazioni, rivalità e contesto da tifo.", "Rivalità e relazioni", "Contenuto mockato, ma già organizzato come pagina strutturata a blocchi riusabili.", historySection, 7,
                Block("text", "Contesto sportivo e culturale", "Pagina tematica", "Questa sezione resta volutamente sobria e priva di asset proprietari: solo struttura, tipografia e contenuti testuali da evolvere.", "Placeholder neutri", "/assets/placeholders/hero-stadium.svg", 1)),
            CreatePage("canti", "/canti", "Le parole dei canti", "Archivio testuale per parole, frammenti e contestualizzazione dei canti.", "Una pagina pensata per liste e testi lunghi", "Il layout favorisce leggibilità, suddivisione in blocchi e futura estensione con categorie o contenuti multimediali.", historySection, 8,
                Block("text", "Archivio testuale", "Pronto per blocchi ordinati", "I blocchi possono diventare strofe, note o schede di contesto. Per ora contengono testo di esempio e struttura coerente.", "Riutilizzo del modello PageBlock", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreatePage("racconti-interviste", "/racconti-interviste", "Racconti e interviste storiche", "Pagina introduttiva verso testimonianze e interviste.", "Voci, racconti e memoria orale", "La pagina è pronta a ospitare in futuro una raccolta più ricca di testimonianze collegate a stagioni o eventi.", historySection, 9,
                Block("text", "Materiale narrativo", "Spazio per testimonianze", "Per il primo rilascio resta una pagina editoriale con struttura aperta. In seguito può diventare una sezione archivio vera e propria.", "Pronta per future collezioni", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreatePage("storia-curva-sud", "/storia-curva-sud", "La storia della Curva Sud", "Pagina di contesto sulla curva, la sua evoluzione e i suoi simboli.", "Una sezione centrale del progetto", "Questa pagina è progettata come long-form content con blocchi verticali ben leggibili e coerenti con la palette del sito.", historySection, 10,
                Block("text", "Evoluzione, gruppi, simboli", "Impianto narrativo", "Layout pensato per alternare testo, citazioni e immagini segnaposto senza appoggiarsi ad asset originali o marchi terzi.", "Responsive e accessibile", "/assets/placeholders/hero-stadium.svg", 1)),
            CreatePage("derby", "/derby", "Il Derby", "Pagina tematica dedicata al derby come evento centrale della memoria sportiva.", "Una sezione evento", "Predisposta per future sottopagine o collegamenti a partite specifiche, immagini e racconti.", archiveSection, 11,
                Block("feature", "Partite e memoria", "Focus tematico", "Nel primo scaffold il derby è una pagina editoriale; il modello dati permette però di collegarlo facilmente alle partite memorabili.", "Espandibile con relazioni future", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreatePage("scudetti", "/scudetti", "Gli scudetti del 1942 e del 1983", "Pagina dedicata ai due scudetti storici richiamati dal sito di riferimento.", "Titoli e memoria collettiva", "Sezione long-form con blocchi dedicati ai due titoli storici, pronta a essere approfondita con gallerie e testimonianze.", historySection, 12,
                Block("text", "1942", "Primo scudetto", "Una sezione introduttiva che potrà essere arricchita con cronologie, fotografie e materiali storici.", "Focus storico", "/assets/placeholders/crest-placeholder.svg", 1),
                Block("text", "1983", "Secondo scudetto", "Seconda sezione tematica con spazio per racconti, note e collegamenti ad altri archivi.", "Secondo focus storico", "/assets/placeholders/gallery-placeholder.svg", 2)),
            CreatePage("manifesto", "/manifesto", "Il manifesto degli ultras", "Pagina editoriale manifesto, con tono forte ma struttura leggibile e moderna.", "Una pagina valoriale e programmatica", "Il layout mette in evidenza titoli, accenti cromatici e blocchi di testo brevi in stile manifesto.", historySection, 13,
                Block("quote", "Idee, identità, appartenenza", "Pagina manifesto", "Contenuto mockato con impianto tipografico forte, pronto a essere sostituito con testi definitivi.", "Stile deciso ma pulito", "/assets/placeholders/hero-stadium.svg", 1)),
            CreatePage("bandiere", "/bandiere", "Le bandiere della Roma", "Pagina tematica su simboli, colori e immaginario.", "Simboli e riconoscibilità", "Sezione pensata per ospitare storie, immagini segnaposto e blocchi descrittivi dedicati ai simboli più rappresentativi.", historySection, 14,
                Block("text", "Colori e simboli", "Una scheda iconografica", "Questa pagina usa solo placeholder e testi neutri, ma mantiene il peso visivo della sezione originale.", "No asset proprietari", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreatePage("chat", "/chat", "Chat", "Pagina community con orari e spiegazione del canale di incontro.", "Uno spazio comunitario", "Per il primo scaffold la chat è descritta come punto di ritrovo e non integra una chat reale; il layout e il modello permettono di aggiungerla in seguito.", communitySection, 15,
                Block("feature", "Incontro e coordinamento", "Placeholder funzionale", "Puoi sostituire in futuro questo blocco con un embed reale, una WebSocket room o una semplice integrazione esterna.", "Nessuna logica realtime implementata", "/assets/placeholders/hero-stadium.svg", 1)),
            CreatePage("links", "/links", "Collegamenti utili", "Raccolta di link e riferimenti esterni organizzati per gruppi.", "Directory esterna ordinata", "Questa sezione è già supportata anche da una risorsa backend dedicata che restituisce gruppi e link strutturati.", archiveSection, 16,
                Block("text", "Directory ordinata", "Doppio livello di contenuto", "La pagina può usare sia i propri blocchi editoriali sia i gruppi di link provenienti dall'endpoint specifico.", "Supporto dati strutturati", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreatePage("contatti", "/contatti", "Scrivetemi", "Pagina contatti con recapiti e form mockato persistito.", "Contatti e messaggi", "Il form salva messaggi mock nel database di sviluppo per permettere una UX realistica e un passaggio naturale a future API reali.", communitySection, 17,
                Block("feature", "Form pronto a evolvere", "Persistenza locale", "I messaggi finiscono in una tabella dedicata e possono essere sostituiti da invii reali o workflow moderati in un secondo momento.", "ContactMessages", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreatePage("guestbook", "/guestbook", "Libro degli ospiti", "Pagina community per lasciare messaggi pubblici mockati.", "Una sezione partecipativa semplice", "Gli inserimenti vengono salvati nel database SQLite di sviluppo e ritornano subito al frontend.", communitySection, 18,
                Block("feature", "Messaggi persistiti", "Feedback immediato", "Questa parte rende il sito subito navigabile e interattivo senza introdurre business logic complessa.", "GuestbookEntries", "/assets/placeholders/gallery-placeholder.svg", 1))
        };

        dbContext.Pages.AddRange(pages);

        var groupsOverviewPage = pages.Single(x => x.Slug == "gruppi-ultras");
        dbContext.Pages.AddRange(
            CreateChildPage(
                "cucs",
                "/gruppi-ultras/cucs",
                "C.U.C.S.",
                "Scheda mock di un gruppo storico, utile per rendere coerente il routing di dettaglio.",
                "Scheda gruppo: C.U.C.S.",
                "Dettaglio dimostrativo per una pagina figlia del percorso gruppi ultras.",
                historySection,
                groupsOverviewPage,
                1,
                Block("text", "Contesto", "Scheda dimostrativa", "Questa pagina esiste per mostrare una gerarchia reale tra indice gruppi e dettagli navigabili.", "Dettaglio contenuto persistito", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreateChildPage(
                "boys-roma",
                "/gruppi-ultras/boys-roma",
                "Boys Roma",
                "Seconda scheda mock utile per testare pagine figlie e slug diversi.",
                "Scheda gruppo: Boys Roma",
                "Dettaglio dimostrativo con struttura identica e contenuto sostituibile.",
                historySection,
                groupsOverviewPage,
                2,
                Block("text", "Evoluzione", "Struttura pronta a crescere", "Puoi trasformare questa scheda in una pagina ricca con gallerie, anni, testimonianze e blocchi editoriali.", "Layout condiviso", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreateChildPage(
                "ultras-romani",
                "/gruppi-ultras/ultras-romani",
                "Ultras Romani",
                "Terzo dettaglio mock per verificare la coerenza del pattern padre/figlio.",
                "Scheda gruppo: Ultras Romani",
                "Esempio di pagina figlia direttamente richiamabile dal routing Angular.",
                historySection,
                groupsOverviewPage,
                3,
                Block("text", "Identita", "Pagina figlia navigabile", "Lo scopo non e riprodurre un contenuto definitivo ma mostrare una modellazione piu fedele alle sottosezioni del sito.", "Routing coerente", "/assets/placeholders/hero-stadium.svg", 1)));

        dbContext.NavigationMenus.Add(new NavigationMenu
        {
            Key = "main",
            Name = "Main navigation",
            Items =
            [
                Nav("Pagina iniziale", "/", "Accesso alla homepage", 1),
                Nav("Premessa", "/premessa", "Origine del progetto", 2),
                Nav("Storia della Roma", "/storia-roma", "Contesto storico del club", 3),
                Nav("Stagione corrente", "/stagione-corrente", "Contenuti recenti e stagione", 4),
                Nav("Gruppi ultras", "/gruppi-ultras", "Sezione gruppi", 5),
                Nav("Fotografie", "/fotografie", "Gallerie e raccolte", 6),
                Nav("Cronaca", "/cronaca", "Rassegna e articoli", 7),
                Nav("Amici e nemici", "/amici-nemici", "Relazioni e rivalità", 8),
                Nav("Canti", "/canti", "Archivio testuale", 9),
                Nav("Partite memorabili", "/partite-memorabili", "Match storici", 10),
                Nav("Racconti e interviste", "/racconti-interviste", "Testimonianze e interviste", 11),
                Nav("Storia Curva Sud", "/storia-curva-sud", "Sezione curva", 12),
                Nav("Derby", "/derby", "Focus derby", 13),
                Nav("Scudetti", "/scudetti", "Titoli storici", 14),
                Nav("Manifesto", "/manifesto", "Pagina manifesto", 15),
                Nav("Bandiere", "/bandiere", "Simboli e colori", 16),
                Nav("Aggiornamenti", "/aggiornamenti", "Ultime pubblicazioni", 17),
                Nav("Guestbook", "/guestbook", "Libro degli ospiti", 18),
                Nav("Links", "/links", "Collegamenti utili", 19),
                Nav("Contatti", "/contatti", "Scrivici", 20),
                Nav("Chat", "/chat", "Spazio community", 21)
            ]
        });

        dbContext.Galleries.AddRange(
            new Gallery
            {
                Slug = "fotografie-curva",
                Title = "Fotografie della curva",
                Summary = "Raccolta introduttiva con placeholder visivi per la sezione fotografica.",
                CoverImageUrl = "/assets/placeholders/gallery-placeholder.svg",
                Featured = true,
                Items =
                [
                    GalleryItem("Ingresso allo stadio", "Placeholder neutro per fotografie di atmosfera.", 1),
                    GalleryItem("Coreografia storica", "Segnaposto per una raccolta di immagini verticali.", 2),
                    GalleryItem("Trasferta", "Segnaposto per gallerie a tema trasferte.", 3)
                ]
            },
            new Gallery
            {
                Slug = "simboli-e-bandiere",
                Title = "Simboli e bandiere",
                Summary = "Galleria dedicata a colori, striscioni e iconografia.",
                CoverImageUrl = "/assets/placeholders/crest-placeholder.svg",
                Featured = false,
                Items =
                [
                    GalleryItem("Bandiera storica", "Immagine sostituibile con asset proprietario tuo, non del sito di riferimento.", 1),
                    GalleryItem("Dettaglio tessuto", "Placeholder grafico riusabile.", 2)
                ]
            },
            new Gallery
            {
                Slug = "partite-e-tifo",
                Title = "Partite e tifo",
                Summary = "Raccolta ponte tra fotografie e partite memorabili.",
                CoverImageUrl = "/assets/placeholders/hero-stadium.svg",
                Featured = true,
                Items =
                [
                    GalleryItem("Pre-partita", "Immagine segnaposto per l'attesa sugli spalti.", 1),
                    GalleryItem("Momento chiave", "Placeholder per frame e fotografie di gioco.", 2),
                    GalleryItem("Post-partita", "Segnaposto per archivio conclusivo.", 3)
                ]
            });

        dbContext.Updates.AddRange(
            new UpdateEntry
            {
                Slug = "roma-atalanta-aprile-2026",
                Title = "Roma / Atalanta",
                Summary = "Aggiornamento mock che simula una pubblicazione recente legata a una partita.",
                Body = "Una nuova pagina dedicata alla partita è stata aggiunta all'archivio mock.\n\nQuesta voce dimostra come popolare teaser, liste e dettagli dal database persistito.",
                PublishedOn = new DateOnly(2026, 4, 19),
                Featured = true
            },
            new UpdateEntry
            {
                Slug = "roma-pisa-aprile-2026",
                Title = "Roma / Pisa",
                Summary = "Nuovo contenuto inserito nell'archivio della stagione corrente.",
                Body = "Voce di aggiornamento con testo volutamente breve e realistico.\n\nPuoi sostituire facilmente questi contenuti con editoriali veri senza toccare il frontend.",
                PublishedOn = new DateOnly(2026, 4, 11),
                Featured = false
            },
            new UpdateEntry
            {
                Slug = "inter-roma-aprile-2026",
                Title = "Inter / Roma",
                Summary = "Pagina mock dedicata a una trasferta di rilievo.",
                Body = "Questo aggiornamento riempie la lista cronologica e aiuta a verificare il routing dettaglio.", 
                PublishedOn = new DateOnly(2026, 4, 6),
                Featured = false
            },
            new UpdateEntry
            {
                Slug = "nuova-sezione-fotografie",
                Title = "Nuova sezione fotografie",
                Summary = "Inseriti nuovi placeholder e nuova galleria introduttiva.",
                Body = "Aggiornamento tecnico/editoriale utile per mostrare casi diversi nel feed: partite, contenuti statici, gallerie.",
                PublishedOn = new DateOnly(2026, 2, 11),
                Featured = true
            });

        dbContext.Matches.AddRange(
            new MatchFeature
            {
                Slug = "real-madrid-roma-2002",
                Title = "Real Madrid / Roma",
                Summary = "Una partita memorabile usata come esempio di dettaglio ricco.",
                Opponent = "Real Madrid",
                Venue = "Stadio Bernabeu",
                MatchDate = new DateOnly(2002, 10, 30),
                Scoreline = "0-1",
                CoverImageUrl = "/assets/placeholders/hero-stadium.svg",
                Sections =
                [
                    MatchSection("intro", "Il contesto", "Una trasferta europea iconica raccontata qui con testo di esempio, immagini segnaposto e struttura a sezioni.", 1),
                    MatchSection("tifo", "Il tifo", "Questa sezione simula il racconto sugli spalti e sull'atmosfera, mantenendo un tono descrittivo ma neutro.", 2),
                    MatchSection("cronaca", "La cronaca", "Dettaglio sintetico dell'evento per popolare la pagina e verificare il template dettaglio.", 3)
                ]
            },
            new MatchFeature
            {
                Slug = "roma-juventus-2004",
                Title = "Roma / Juventus",
                Summary = "Partita di rilievo con contenuti mockati ma struttura realistica.",
                Opponent = "Juventus",
                Venue = "Stadio Olimpico",
                MatchDate = new DateOnly(2004, 2, 8),
                Scoreline = "4-0",
                CoverImageUrl = "/assets/placeholders/gallery-placeholder.svg",
                Sections =
                [
                    MatchSection("intro", "Una serata netta", "Esempio di scheda partita con una gerarchia moderna e leggibile.", 1),
                    MatchSection("galleria", "Materiali collegati", "Qui in futuro possono comparire link a immagini, video o gallerie correlate.", 2)
                ]
            },
            new MatchFeature
            {
                Slug = "roma-feyenoord-2022",
                Title = "Roma / Feyenoord",
                Summary = "Partita più recente inserita per avere un dataset misto tra epoche diverse.",
                Opponent = "Feyenoord",
                Venue = "Tirana, Arena Kombetare",
                MatchDate = new DateOnly(2022, 5, 25),
                Scoreline = "1-0",
                CoverImageUrl = "/assets/placeholders/crest-placeholder.svg",
                Sections =
                [
                    MatchSection("intro", "Finale europea", "Dettaglio mock che permette di testare date, venue, scoreline e blocchi multipli.", 1),
                    MatchSection("memoria", "Un riferimento recente", "Questa voce bilancia il dataset storico con un evento più vicino nel tempo.", 2)
                ]
            });

        dbContext.LinkGroups.AddRange(
            new LinkGroup
            {
                Slug = "roma",
                Title = "Link AS Roma",
                Summary = "Riferimenti generici dedicati al mondo Roma.",
                Links =
                [
                    External("Archivio club", "https://example.com/archivio-club", "Segnaposto per archivio storico.", 1),
                    External("Statistiche stagionali", "https://example.com/statistiche", "Segnaposto per dati e risultati.", 2)
                ]
            },
            new LinkGroup
            {
                Slug = "ultras",
                Title = "Link sul tifo",
                Summary = "Directory tematica per cultura, tifo e racconti.",
                Links =
                [
                    External("Cultura curva", "https://example.com/cultura-curva", "Segnaposto per contenuti tematici.", 1),
                    External("Archivio trasferte", "https://example.com/trasferte", "Segnaposto per contenuti di viaggio e tifo.", 2)
                ]
            },
            new LinkGroup
            {
                Slug = "community",
                Title = "Community",
                Summary = "Raccolta di punti di contatto e risorse generiche.",
                Links =
                [
                    External("Forum esterno", "https://example.com/forum", "Segnaposto per futura integrazione community.", 1),
                    External("Newsletter", "https://example.com/newsletter", "Segnaposto per futuri contenuti editoriali.", 2)
                ]
            });

        dbContext.ContactInfos.Add(new ContactInfo
        {
            Title = "Scrivici",
            IntroText = "Per questo scaffold i contatti sono mockati ma persistiti. Il form salva sul database locale e ti permette di sostituire il comportamento con una API reale in seguito.",
            Email = "redazione@example.com",
            SecondaryEmail = "community@example.com",
            ChatInfo = "Appuntamento community: lunedi e martedi in tarda serata. Qui è solo descrittivo, non realtime."
        });

        dbContext.GuestbookEntries.AddRange(
            new GuestbookEntry
            {
                DisplayName = "Vecchio Leone",
                Message = "Prima firma di esempio per mostrare la sezione guestbook gia popolata.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
                IsApproved = true
            },
            new GuestbookEntry
            {
                DisplayName = "Curva in Viaggio",
                Message = "Secondo messaggio mock utile per verificare lista, date e persistenza locale.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3),
                IsApproved = true
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureIncrementalContentAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.Pages.AnyAsync(x => x.Slug == "cucs", cancellationToken))
        {
            return;
        }

        var historySection = await dbContext.SiteSections.SingleAsync(x => x.Slug == "storia", cancellationToken);
        var groupsOverviewPage = await dbContext.Pages.SingleAsync(x => x.Slug == "gruppi-ultras", cancellationToken);

        dbContext.Pages.AddRange(
            CreateChildPage(
                "cucs",
                "/gruppi-ultras/cucs",
                "C.U.C.S.",
                "Scheda mock di un gruppo storico, utile per rendere coerente il routing di dettaglio.",
                "Scheda gruppo: C.U.C.S.",
                "Dettaglio dimostrativo per una pagina figlia del percorso gruppi ultras.",
                historySection,
                groupsOverviewPage,
                1,
                Block("text", "Contesto", "Scheda dimostrativa", "Questa pagina esiste per mostrare una gerarchia reale tra indice gruppi e dettagli navigabili.", "Dettaglio contenuto persistito", "/assets/placeholders/crest-placeholder.svg", 1)),
            CreateChildPage(
                "boys-roma",
                "/gruppi-ultras/boys-roma",
                "Boys Roma",
                "Seconda scheda mock utile per testare pagine figlie e slug diversi.",
                "Scheda gruppo: Boys Roma",
                "Dettaglio dimostrativo con struttura identica e contenuto sostituibile.",
                historySection,
                groupsOverviewPage,
                2,
                Block("text", "Evoluzione", "Struttura pronta a crescere", "Puoi trasformare questa scheda in una pagina ricca con gallerie, anni, testimonianze e blocchi editoriali.", "Layout condiviso", "/assets/placeholders/gallery-placeholder.svg", 1)),
            CreateChildPage(
                "ultras-romani",
                "/gruppi-ultras/ultras-romani",
                "Ultras Romani",
                "Terzo dettaglio mock per verificare la coerenza del pattern padre/figlio.",
                "Scheda gruppo: Ultras Romani",
                "Esempio di pagina figlia direttamente richiamabile dal routing Angular.",
                historySection,
                groupsOverviewPage,
                3,
                Block("text", "Identita", "Pagina figlia navigabile", "Lo scopo non e riprodurre un contenuto definitivo ma mostrare una modellazione piu fedele alle sottosezioni del sito.", "Routing coerente", "/assets/placeholders/hero-stadium.svg", 1)));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Page CreatePage(
        string slug,
        string route,
        string title,
        string summary,
        string heroTitle,
        string heroText,
        SiteSection section,
        int sortOrder,
        params PageBlock[] blocks) =>
        new()
        {
            Slug = slug,
            Route = route,
            Title = title,
            Summary = summary,
            HeroTitle = heroTitle,
            HeroText = heroText,
            SeoTitle = title,
            SeoDescription = summary,
            SiteSection = section,
            ShowInNavigation = true,
            SortOrder = sortOrder,
            Blocks = blocks
        };

    private static Page CreateChildPage(
        string slug,
        string route,
        string title,
        string summary,
        string heroTitle,
        string heroText,
        SiteSection section,
        Page parentPage,
        int sortOrder,
        params PageBlock[] blocks) =>
        new()
        {
            Slug = slug,
            Route = route,
            Title = title,
            Summary = summary,
            HeroTitle = heroTitle,
            HeroText = heroText,
            SeoTitle = title,
            SeoDescription = summary,
            SiteSection = section,
            ParentPage = parentPage,
            ShowInNavigation = false,
            SortOrder = sortOrder,
            Blocks = blocks
        };

    private static PageBlock Block(
        string type,
        string heading,
        string subheading,
        string body,
        string accent,
        string imageUrl,
        int sortOrder) =>
        new()
        {
            BlockType = type,
            Heading = heading,
            Subheading = subheading,
            Body = body,
            AccentText = accent,
            ImageUrl = imageUrl,
            SortOrder = sortOrder
        };

    private static NavigationItem Nav(string label, string route, string description, int sortOrder) =>
        new()
        {
            Label = label,
            Route = route,
            Description = description,
            SortOrder = sortOrder
        };

    private static GalleryItem GalleryItem(string title, string caption, int sortOrder) =>
        new()
        {
            Title = title,
            Caption = caption,
            ImageUrl = "/assets/placeholders/gallery-placeholder.svg",
            SortOrder = sortOrder
        };

    private static MatchSection MatchSection(string type, string title, string body, int sortOrder) =>
        new()
        {
            SectionType = type,
            Title = title,
            Body = body,
            SortOrder = sortOrder
        };

    private static ExternalLink External(string label, string url, string description, int sortOrder) =>
        new()
        {
            Label = label,
            Url = url,
            Description = description,
            SortOrder = sortOrder
        };
}
