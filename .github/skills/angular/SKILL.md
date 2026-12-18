---
name: angular
description: >-
  Regeln für Angular-Arbeit: Standalone-Komponenten, Signals, inject(),
  provideAppInitializer, HttpClient und Interceptors, RxJS mit takeUntilDestroyed,
  Lazy Routes mit loadComponent, Change Detection mit OnPush, Formulare,
  Testen mit TestBed und Vitest, ng build und ng test. Anwenden bei Angular,
  Angular 20, Angular 21, Component, Standalone, Signal, computed, effect,
  inject, provideAppInitializer, APP_INITIALIZER, HttpClient, Interceptor,
  RxJS, Observable, takeUntilDestroyed, Route, loadComponent, OnPush,
  ChangeDetection, FormControl, Reactive Forms, TestBed, ng build, ng test,
  ng serve und Angular-Fehler.
---

# Angular

Diese Skill fasst die Regeln für die tägliche Angular-Arbeit zusammen. Sie orientiert sich an den Angular-Skills von `jhannka/angular-skills` (`angular-best-practices`, `angular-component-structure`) und an den Angular-Regeln ab Version 20 (Standalone, Signals, `inject()`, `provideAppInitializer`).

## Wann aktivieren

- Der Nutzer sagt „Angular", „Component", „Standalone", „Signal", „computed", „effect", „inject", „provideAppInitializer", „HttpClient", „Interceptor", „RxJS", „Observable", „Route", „loadComponent", „OnPush", „Reactive Forms", „TestBed", „ng build", „ng test".
- Eine `.ts`-Datei mit `@Component`, `@Injectable`, `@Directive`, `@Pipe` oder eine `app.config.ts`, `app.routes.ts`, `angular.json` wird angelegt oder geändert.
- Ein Build, Test oder Lint mit Angular läuft oder schlägt fehl.

## Grundregeln

- **Angular-Version zuerst prüfen:** `package.json` (`@angular/core`), `angular.json` und `node --version`. Die Regeln unten gelten für Angular 20 oder neuer; ältere Projekte weichen ab (NgModules, `*ngIf`/`*ngFor`, `APP_INITIALIZER`).
- **Erst Baseline, dann ändern.** Vor jeder Änderung `ng build`, `ng test` und `ng lint` laufen lassen und das Ergebnis festhalten.
- **Package Manager aus dem Repo ableiten** (Lockfile, `packageManager`), nicht aus Gewohnheit.
- **Keine Abkürzungen, die Prüfungen schwächen:** kein `any`, kein `// @ts-ignore`, kein `ChangeDetectionStrategy.Default` als Bequemlichkeit, kein `subscribe()` ohne Lebenszyklus-Bindung, kein `setTimeout` als Synchronisation.
- **Laufzeitverhalten nicht ändern**, nur um Typen zu befriedigen. Echte Bugs klein und korrekt beheben, benennen und testen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Komponenten

- **Standalone ist der Standard.** `standalone: true` nicht mehr schreiben; NgModules nur in Bestandsprojekten.
- **`inject()` statt Konstruktor-Parameter**, wo es der Stil des Projekts erlaubt. Der Konstruktor injiziert nur, er initialisiert nichts.
- **`ChangeDetectionStrategy.OnPush`** in jeder neuen Komponente.
- **Signals für lokalen Zustand:** `signal`, `computed`, `effect`. `effect` nur für Seiteneffekte, nicht für abgeleiteten Zustand — dafür `computed`.
- **`input()`/`output()`/`model()`** statt `@Input()`/`@Output()` in neuen Komponenten.
- **`@if`, `@for`, `@switch`** statt `*ngIf`, `*ngFor`, `*ngSwitch`. `@for` braucht `track` (stabile ID, nicht der Index, wenn sich die Reihenfolge ändern kann).
- **Kein `ngOnDestroy` für Subscriptions**, die mit `takeUntilDestroyed()` enden. Wo `ngOnDestroy` nötig ist, steht es am Ende der Klasse.
- **Kein `subscribe()` in Methoden, die mehrfach laufen** (Reload, Refresh). Subscriptions einmal in `ngOnInit` oder im Konstruktor aufbauen und mit `takeUntilDestroyed()` beenden; Reload-Methoden lösen nur neu laden aus.
- **Kein `any`.** Für untypisierte Eingaben (JSON, `catch`, Event-Payloads) `unknown` und vor Gebrauch validieren.

## Dependency Injection und Konfiguration

- **`providedIn: 'root'`** für Dienste, die app-weit gelten. Sonst im `providers`-Array der Komponente oder Route.
- **Laufzeit-Konfiguration über `provideAppInitializer`** (Angular 19+), nicht über `APP_INITIALIZER` und nicht über `environment.ts`, wenn der Wert pro Umgebung zur Laufzeit wechseln soll.
- **`provideHttpClient(withInterceptors([...]))`** in `app.config.ts`; `HttpClientModule` ist veraltet.
- **Interceptors als Funktionen** (`HttpInterceptorFn`), nicht als Klassen.
- **`provideRouter(routes)`** mit `loadComponent` für Lazy Routes; `loadChildren` nur für Feature-Bündel.
- **`provideZonelessChangeDetection()`** in neuen Projekten, wenn keine Bibliothek Zone braucht.

## HTTP und Fehler

- **`HttpClient` nur in Diensten**, nicht in Komponenten.
- **Fehler mit `catchError` behandeln** und den `HttpErrorResponse` weiterreichen oder in eine fachliche Fehlermeldung übersetzen; `new Error(error)` verliert Status und Body.
- **`subscribe()` mit Fehler-Callback** oder `catchError`; ein Fehler ohne Behandlung bricht den Stream.
- **`firstValueFrom`/`lastValueFrom`** für `async`/`await`, nicht `toPromise()` (entfernt).
- **Kein `JSON.stringify` von Hand**, wenn `HttpClient` den Body schon serialisiert — außer der Server erwartet genau diese Form (z. B. `$type` als erstes Feld).

## Formulare

- **Reactive Forms** (`FormControl`, `FormGroup`, `FormBuilder`) statt Template-Driven in neuer Entwicklung.
- **Typisierte Formulare** (`FormGroup<{...}>`), kein `FormGroup<any>`.
- **Validatoren als Funktionen**; eigene Validatoren geben `ValidationErrors | null` zurück.
- **`markAllAsTouched()`** vor dem Absenden, damit Fehler sichtbar werden.

## Testen

- **`TestBed`** mit `provideHttpClientTesting()` und `HttpTestingController` für HTTP.
- **`provideRouter([])`** und `provideZonelessChangeDetection()` in Test-Providern, wenn die App sie nutzt.
- **`fixture.componentRef.setInput(...)`** für Signal-Inputs, nicht `component.prop = ...`.
- **`await fixture.whenStable()`** nach `await`-Aufrufen, bevor das DOM geprüft wird.
- **Keine echten HTTP-Aufrufe** in Unit-Tests.

## Qualitätssicherung

- `ng build` (Production-Konfiguration) muss ohne Fehler und ohne neue Warnungen laufen.
- `ng test` muss grün sein; neue Komponenten und Dienste bekommen einen Spec.
- `ng lint` muss grün sein, wenn das Projekt ESLint eingerichtet hat.
- `tsc --noEmit -p tsconfig.app.json` als schneller Typecheck, wenn `ng build` zu lange dauert.
- Vor dem Abschluss die geänderten Dateien und die Ausgabe prüfen, nicht nur den Agentenbericht.

## Pitfalls

- `subscribe()` in `ngOnInit` ohne `takeUntilDestroyed()` → Speicherleck.
- `effect()` für abgeleiteten Zustand → Schleifen und schwer nachvollziehbare Updates; `computed()` nutzen.
- `@for` ohne `track` → DOM wird bei jeder Änderung neu aufgebaut.
- `*ngFor` über ein Array-Literal im Template → neues Array bei jedem Change-Detection-Zyklus.
- `(click)="validate"` statt `(click)="validate()"` → Handler wird nur referenziert, nicht aufgerufen.
- `new Error(error)` in `catchError` → Status und Body gehen verloren.
- `environment.ts` für Werte, die pro Umgebung zur Laufzeit wechseln → Neubau nötig; `provideAppInitializer` nutzen.
- `APP_INITIALIZER` in neuen Projekten → veraltet, `provideAppInitializer` nutzen.
- `HttpClientModule` in `app.config.ts` → veraltet, `provideHttpClient` nutzen.
- `toPromise()` → entfernt, `firstValueFrom`/`lastValueFrom` nutzen.
- `ChangeDetectionStrategy.Default` in neuen Komponenten → unnötige Prüfungen.
- `any` in Formularen und HTTP-Antworten → Fehler erst zur Laufzeit.

## Prüfliste

- [ ] Angular-Version und Package Manager geklärt
- [ ] Baseline (`ng build`, `ng test`, `ng lint`) vor der Änderung festgehalten
- [ ] Standalone-Komponente mit `OnPush`, `inject()`, Signals wo sinnvoll
- [ ] Subscriptions mit `takeUntilDestroyed()` beendet, kein `subscribe()` in Reload-Methoden
- [ ] `@if`/`@for` mit `track` statt `*ngIf`/`*ngFor`
- [ ] Laufzeit-Konfiguration über `provideAppInitializer`, nicht über `environment.ts`
- [ ] HTTP über Dienst, Fehler mit `catchError` behandelt
- [ ] Typisierte Formulare, kein `any`
- [ ] Tests mit `TestBed` und `HttpTestingController`, keine echten HTTP-Aufrufe
- [ ] `ng build`, `ng test`, `ng lint` grün; Ergebnisdateien geprüft
- [ ] Abschlussbericht mit Pass/Fail/Nicht-gelaufen-Ledger und offenen Punkten
