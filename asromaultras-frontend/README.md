# AsromaultrasFrontend

Frontend aggiornato ad Angular **22.3.4**, Angular CLI/build **22.3.2**, Angular Material/CDK **22.3.5** e TypeScript **6.0.3**.

Requisiti Node.js: `^22.22.3 || ^24.15.0 || ^26.0.0`. Usare `npm ci` per riprodurre le dipendenze registrate in `package-lock.json`.

Le migrazioni ufficiali di Angular 22 hanno aggiunto `ChangeDetectionStrategy.Eager` ai componenti esistenti per preservare il comportamento precedente all'introduzione di OnPush come impostazione predefinita. Il client HTTP usa `provideHttpClient()`: Fetch e gia il backend predefinito in Angular 22 e `withFetch()` e deprecato.

## Development server

To start a local development server, run:

```bash
npm ci
npm start
```

Once the server is running, open your browser and navigate to `http://localhost:4200/`. The application will automatically reload whenever you modify any of the source files.

`npm start` configura il proxy `/api` verso `http://localhost:5199`. Avviare anche il backend come descritto nel [README principale](../README.md).

## Code scaffolding

Angular CLI includes powerful code scaffolding tools. To generate a new component, run:

```bash
ng generate component component-name
```

For a complete list of available schematics (such as `components`, `directives`, or `pipes`), run:

```bash
ng generate --help
```

## Building

To build the project run:

```bash
npm run build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

La build accede a Google Fonts per incorporare i font gia presenti nel sito e richiede quindi accesso a Internet.

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
npm test -- --watch=false
```

I test usano il builder ufficiale `@angular/build:unit-test`, Vitest e jsdom. Verificano la validazione del form contatti, la conferma e il reset dopo una risposta HTTP, e il refresh del guestbook dopo un inserimento. Le richieste HTTP sono simulate e non modificano il database. Usare `npm test` per la modalita continua.

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
