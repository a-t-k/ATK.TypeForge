---
name: typescript
description: >-
  Regeln für TypeScript-Arbeit: Projekt einrichten (tsconfig, npm, tsc),
  strict-Modus aktivieren und Fehler sauber beheben, Project References und
  inkrementelle Builds (tsc -b, composite, isolatedDeclarations), Typdeklarationen
  veröffentlichen (.d.ts, exports/types, publint, attw), TypeScript aktualisieren
  und Fehler an TypeScript melden. Anwenden bei TypeScript, tsconfig, tsc,
  strict, noImplicitAny, strictNullChecks, Project References, composite,
  isolatedDeclarations, .d.ts, Declaration, types, exports, publint, attw,
  TypeScript-Update, Upgrade, TS-Fehler und TS-Fehlerbericht.
---

# TypeScript

Diese Skill fasst die Regeln für die Arbeit mit TypeScript zusammen. Sie
orientiert sich an den TypeScript-Skills von `microsoft/typescript-skills`.

## Wann aktivieren

- Der Nutzer sagt „TypeScript", „tsconfig", „tsc", „strict", „Project References", „Declaration", „.d.ts", „types", „TypeScript-Update", „TS-Fehler".
- Eine `tsconfig*.json`, `package.json` (Scripts, `exports`, `types`) oder eine `.ts`/`.d.ts`-Datei wird angelegt oder geändert.
- Ein Build, Typecheck, Test oder Lint mit TypeScript läuft oder schlägt fehl.

## Grundregeln

- **Erst Baseline, dann ändern.** Vor jeder Änderung Build, Typecheck, Test und Lint laufen lassen und das Ergebnis festhalten. Spätere Fehler lassen sich so eindeutig zuordnen.
- **Package Manager und Node-Version aus dem Repo ableiten** (Lockfile, `packageManager`, `engines.node`, `.nvmrc`, CI), nicht aus Gewohnheit.
- **Lokalen Compiler verwenden** (`node_modules/.bin/tsc` oder `npm exec --no-install tsc -- -v`). Kein nacktes `npx tsc` als Verfügbarkeitstest — es kann das unverwandte npm-Paket `tsc` installieren.
- **Fehlende Abhängigkeiten zuerst installieren** (`npm ci`, `yarn install --immutable`, `pnpm install --frozen-lockfile`), dann Version, Build, Lint und Test prüfen.
- **Laufende Befehle zu Ende bringen.** Terminal-ID, Teilausgabe oder Prompt sind „ausstehend", nie „bestanden". Denselben Vorgang pollen, bis er endet, und das Exit-Ergebnis festhalten.
- **Keine Abkürzungen, die Prüfungen schwächen:** kein `strict: false`, kein `skipLibCheck` aus Bequemlichkeit, keine neuen `exclude`/`include`-Verengungen, kein `transpileOnly`, kein `// @ts-ignore`/`@ts-nocheck`/`@ts-expect-error` zum Verstecken von Fehlern, kein neues `any`, keine Doppel-Assertions (`as unknown as T`), keine breiten `!`.
- **Laufzeitverhalten nicht ändern**, nur um Typen zu befriedigen. Echte Bugs klein und korrekt beheben, benennen und testen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Projekt einrichten

- `npm install --save-dev typescript@latest` (oder der Package Manager des Nutzers).
- `npx tsc --init` ausführen und die vorgeschlagenen Anpassungen in `tsconfig.json` übernehmen:
  - Serverseitig/lokale Skripte: `node` in `types` und `npm install --save-dev @types/node`.
  - `rootDir` auf `src`, `outDir` auf `dist`.
  - Bundler (vite, esbuild o. ä.): `moduleResolution` auf `bundler`; spezifische Bundler-Infos gehen vor.
- `src`-Ordner anlegen und TypeScript-Dateien dort ablegen.
- Build-Skript in `package.json` ergänzen, das `tsc` ausführt; bei Bundler zusätzlich dessen Build-Skript.
- Node 22.18.0 oder neuer: `tsx` ist nicht mehr nötig. `erasableSyntaxOnly` und `rewriteRelativeImportExtensions` aktivieren und `node src/index.ts` direkt ausführen.

## Strict-Modus aktivieren

- `"strict": true` in **jeder** Konfiguration setzen, die Projektcode prüft — auch in Test- und Sekundärkonfigurationen (`tsconfig.*.json`, `extends`-Ketten, `references`, Monorepo-Pakete, Test-Runner-Configs).
- Große Projekte dürfen schrittweise aktivieren (`noImplicitAny`, `strictNullChecks`, `strictFunctionTypes`, `strictPropertyInitialization`, `useUnknownInCatchVariables`, …), Endzustand ist aber `strict: true`.
- Kein Compiler- oder Dependency-Upgrade nur wegen strict; nur wenn strict es wirklich verlangt (z. B. fehlende `@types/*`), Manifest, Lockfile und Package Manager synchron halten.

### Fehler durch Modellierung beheben

Bevorzugt in dieser Reihenfolge:

1. Präzise Annotationen: strukturelle Interfaces/Type-Aliase, rekursive Datentypen, diskriminierte Unions, Literal-Typen.
2. An Grenzen eingrenzen: Type Guards, `in`/`typeof`/`instanceof`, `unknown` für wirklich untypisierte Eingaben (JSON, Catch-Variablen, Event-Payloads), vor Gebrauch validiert.
3. Generische Beziehungen erhalten: Typparameter, Mapped-, Conditional- und Indexed-Access-Typen an ihre Eingaben gebunden halten; nicht zu `object`, `Function`, `Record<string, any>` oder `any` kollabieren.
4. `null`/`undefined` mit echten Prüfungen, verhaltensgleichen Defaults, optional chaining oder korrigierter Deklaration behandeln. `!` nur bei garantierter, dokumentierter Invariante.
5. `this`-Parameter, Overloads oder Generics für Callback-/Receiver-Probleme.

### Legitime Ausnahmen vs. Umgehungen

- `@ts-expect-error` in einem dedizierten negativen Typ-Test („darf nicht kompilieren") ist legitim: in Test-/Type-Test-Dateien, mit einzeiliger Begründung, im Bericht als beabsichtigt ausweisen.
- Vorhandene `any`/Casts sind keine neuen Regressionen, aber nicht in neuen Code kopieren und beim Bearbeiten der Zeile möglichst enger ziehen.
- Kann ein Fehler wirklich nicht modelliert werden (z. B. fehlerhafte Fremd-Deklaration), die engste lokale Ausnahme mit Kommentar (warum, was sie entfernt) nutzen und im Bericht auflisten. Nie als Standard.
- Vor eigener Deklaration/Ambient-Modul/Ersatz für Dependency-Typen die installierten Deklarationen und Upstream-Type-Einstiege prüfen und bevorzugen. Ein Ersatz braucht Vertragsnachweis: Quelle der API/Invariante, ursprüngliche Generic-/Argument-/Ergebnisbeziehungen erhalten, gültige Nutzung kompiliert, ungültige wird weiter abgelehnt.

## Project References und inkrementelle Builds

- Lösungskonfiguration an der Wurzel (`"files": []`, `"references": [...]`), damit `tsc -b` die Projekte baut und die Wurzel nicht selbst alles prüft.
- Jedes Paket bekommt ein Emission-Projekt mit `composite` (impliziert `declaration`), `rootDir`/`outDir` oder `emitDeclarationOnly` und eigenem `tsBuildInfoFile`, falls der Default kollidiert. Tests, Skripte und Tooling in eigene Projekte oder den bestehenden breiten Checker.
- `references` aus **beiden** Quellen ableiten: Paket-Manifeste (`dependencies`, `peerDependencies`, `optionalDependencies`, Workspace-Links) und tatsächliche Source-Imports (inkl. Aliase und relative Cross-Package-Imports). Fehlende direkte Kanten und Zyklen prüfen; der ganze Graph muss von der Wurzel erreichbar sein.
- **Paketgrenzen sind hart:** ein Paket, eigene Projekte; `rootDir` nie über das Paket legen; nie `../`-Pfade eines anderen Pakets inkludieren. Importiert B Dateien aus A, bleiben sie in A und B bekommt eine `references`-Kante zu A.
- **Eigene Quelldateien nie aus dem Emission-Projekt ausschließen**, um Fehler zu reduzieren. Nur Tests, Demos, Skripte und generierte Ausgaben dürfen draußen bleiben und müssen anders geprüft werden.
- **Alle TypeScript-Endungen abdecken:** Verzeichnis-Includes bevorzugen (`"include": ["src"]`). Bei Globs `**/*.ts`, `**/*.tsx`, `**/*.mts`, `**/*.cts` listen — `**/*.ts` allein verliert `.mts`, `.cts`, `.tsx` und `.d.mts`.
- Pfadbehaftete Optionen (`include`, `files`, `exclude`, `outDir`, `rootDir`, `baseUrl`, `tsBuildInfoFile`) werden relativ zur **deklarierenden** Konfiguration aufgelöst. Paketlokal halten oder `${configDir}` (TS 5.5+) bewusst nutzen.
- Effektive Konfiguration mit dem Compiler prüfen (`tsc --showConfig -p <project>`, `tsc -p <project> --listFilesOnly`), nicht per `JSON.parse` — tsconfig ist JSONC mit `extends`-Arrays.
- In Workspace-Monorepos `npx --yes @monorepo-utils/workspaces-to-typescript-project-references --check` vom Repo-Root laufen lassen; Abweichungen durch `references` beheben, nie durch Verschieben/Löschen/Ausschließen von Quellen.
- Bestehende Root-Skripte (`build`/`typecheck`) auf `tsc -b` umstellen. Kein neues Skript, das niemand aufruft. Bundler, Task-Runner und JS-Emission erhalten; Declaration-Build als bewussten Schritt integrieren.
- Caches von Task-Runnern können einen kaputten Build verstecken: mindestens einmal ungecacht/clean bauen.

### isolatedDeclarations

- Braucht `declaration` oder `composite`. Aktivieren ist eine Source-Migration: exportierte Funktionen, Variablen, Klassen und Objekt-Member brauchen explizite Annotationen.
- Jeder Declaration-Pfad liest die Option — auch Bundler/Wrapper (`tsdown`/`rolldown-plugin-dts`, `tsup`, `unbuild`, `vite-plugin-dts`, `preconstruct`, `vue-tsc`). Nach dem Aktivieren den echten `build` laufen lassen, nicht nur `tsc -b`.
- Fehler (TS9007, TS9010, TS9011, TS9038, …) paketweise in Abhängigkeitsreihenfolge beheben. Hunderte Annotationen sind normal und die eigentliche Arbeit.
- Annotationen von Hand schreiben: kleinste lesbare Annotation, die dem inferierten Typ (dem alten `.d.ts`) entspricht. Bestehenden benannten Typ bevorzugen, nie zu `any`/`unknown` verbreitern. Nach dem ersten Durchgang sofort die API-/Declaration-Snapshot-Tests laufen lassen.
- Konflikte prüfen: TS5053 (`allowJs` + `isolatedDeclarations`) → `"allowJs": false` im Emission-Projekt ohne JS-Inputs, JS-Dateien anders prüfen. Tooling-Konflikte (TS5069) mit separater Tooling-Konfiguration lösen, nicht durch Entfernen der Option aus der Library-Emission.
- Nie mit aktivem `isolatedDeclarations` in einer Konfiguration enden, die der native Build liest und die noch fehlschlägt.

### Öffentliche API nicht schwächen

- Annotation beschreibt den inferierten Typ, nicht einen loseren. Bestehende benannte Typen oder die treue strukturelle Form verwenden; Generics, Overloads, Literal-Diskriminanten, Optionalität, `readonly` erhalten.
- Emittierte `.d.ts` bzw. API-Reports vorher/nachher vergleichen; repräsentative Konsumenten kompilieren.
- Generierte Snapshot-/API-Report-Dateien **nie von Hand** bearbeiten — nur das Tool schreibt sie. Jede Abweichung klassifizieren:
  - Signatur geändert (Typ, Generic, Optionalität, `readonly`, Overload-Set, Export) → Annotation korrigieren, nicht regenerieren.
  - Nur Printer-Unterschiede (Quote-Stil, `import("m").T` vs. importiertes `T`, Reihenfolge, Whitespace, weggelassene Default-Typargumente) → mit dem normalen Update-Flag des Testtools aktualisieren.
  - Verweigert ein Breaking-Guard das Update, einmalig mit dokumentiertem Override (z. B. tsnapi `allowBreaking`, api-extractor `--local`) scoped regenerieren und temporäre Config-Änderung zurücknehmen. Nie einen „allow breaking"-Override im Repo lassen und nie bei geänderter Signatur nutzen.
  - Danach im normalen Vergleichsmodus erneut laufen lassen; muss bestehen.
- Im Abschlussbericht sagen, ob Snapshots unverändert oder regeneriert wurden, und jedes regenerierte Symbol mit Printer-Begründung nennen.

## Typdeklarationen veröffentlichen

Ziel: Jeder öffentliche Einstiegspunkt löst **aus dem gepackten Tarball** zu einer Deklaration auf.

1. **Preflight:** Repo-Root und Paketpfad absolut notieren, Package Manager aus Lockfile, Node deklariert vs. tatsächlich, vorhandene Tools (`typescript`, Bundler, `publint`, `@arethetypeswrong/cli`), Lifecycle-Skripte (`prepare`, `prepack`, `prebuild`, `pretest`, `build`, `test`), Monorepo-Voraussetzungen. Jeden Befehl mit eigenem Verzeichnis ausführen (`npm --prefix <abs-pkg-dir> run build`).
2. **Alle öffentlichen Einstiegspunkte inventarisieren:** `main`, `module`, `browser`, `types`/`typings`, **jeder** `exports`-Schlüssel (`"."`, `"./browser"`, `"./api"`, Wildcards), **jede** Bedingung darin (`import`, `require`, `node`, `browser`, `default`), `typesVersions`. Ohne `exports`-Map sind alle veröffentlichten Dateien erreichbar — Deep-Imports (`grep -rn "from '<pkg>/"`) mit aufnehmen, sonst ist eine neue `exports`-Map ein Breaking Change. Legacy-Array-Form von `exports` mechanisch auslesen.
3. **Deklarationen emittieren** im bestehenden Build: `tsc` → `"declaration": true`; `tsup` → `dts: true`; `vite` → `vite-plugin-dts`; `rollup` → `rollup-plugin-dts`; `esbuild` → `tsc --emitDeclarationOnly` daneben; `api-extractor` → Rollup vieler `.d.ts`. Keinen parallelen Build erfinden. Plugin-Optionen aus der installierten Version lesen, nicht aus dem Gedächtnis. Handgeschriebene `.d.ts`-Inputs kopiert `tsc` nicht — kopieren oder bündeln. Nur veröffentlichte Quellen emittieren. `noEmit: true` nicht umdrehen, sondern Build-Config/`tsconfig.build.json` nutzen. Lockfile bei neuer Build-Dependency aktualisieren. Ausgabe auf Platte prüfen (`find <outDir> -name '*.d.*ts'`).
4. **Jeden Einstiegspunkt zur Deklaration routen:** `types` **innerhalb** des Format-Zweigs, direkt vor dessen `default`; `default` immer zuletzt. Endung passend zum JS-Einstieg: `.js` → `.d.ts`, `.mjs` → `.d.mts`, `.cjs` → `.d.cts` — für jeden Format-Zweig. Legacy-Node10 ignoriert `exports` und liest Top-Level-`types` bzw. `typesVersions` (auf CJS-Deklaration zeigen).
5. **Deklarationen ins Tarball:** `files` (inkl. Negationen wie `"!*.d.ts"`), `.npmignore` (nacktes `*.ts` schließt `.d.ts` aus → `!**/*.d.ts`), `.gitignore`-Fallback, `clean`-Schritt prüfen. Ein echtes Tarball mit Lifecycle-Skripten erzeugen (`npm pack --pack-destination <workspace>`), Pfade exakt gegen `tar -tzf` prüfen. Kein `--ignore-scripts` als Release-Nachweis.
6. **Als Konsument verifizieren:** `npx --yes publint run <tarball>` und `npx --yes @arethetypeswrong/cli --format table <tarball>`. `attw` ist der wichtigste Check (pro Einstiegspunkt). Ein `attw`-Fehler in einem unterstützten Modus ist ein Fehler — beheben oder als offenen Fehler berichten, nie stillschweigend verwerfen. Checker-Fehlverhalten in vier Arten sortieren (echte Diagnose, Crash → einmal mit anderem Input retry, Artefakt-Diskrepanz, optionale Suggestion). Offline/defekt: gepackten Konsumenten-Check nutzen (Tarball in Wegwerf-Konsument installieren, jeden Einstiegspunkt in jedem Modus typechecken; Deep-Imports und konkrete Wildcard-Subpfade als Argumente übergeben).
7. **Build nicht brechen:** Declaration-Emission ändert, was der Compiler prüft („has or is using name X … but cannot be named", private Symbole, Deprecation-Fehler). Nach Änderungen die davon invalidierten Checks laufen lassen: Source/Config → Build, Pack, Konsumenten-Checks, Tests; nur `package.json`-Routen → Routing/Pack; Dependencies/Lockfile → Frozen-Install, Build, Tests, Pack, Konsumenten-Checks. Ein bestandener Check bleibt gültig, bis sich etwas ändert, wovon er abhängt.

## TypeScript aktualisieren

- **Baseline:** `npx -y @sanders_n/check-ts7@0.1` vom Repo-Root (listet `typescript`-Deklarationen, die 7.x noch nicht erlauben, und abgelehnte tsconfig-Optionen). Package Manager, `engines.node`, `node --version`, Root-Skripte (`build`, `typecheck`, `test`, `lint`) notieren und je einmal laufen lassen. Rote Baseline ist Information, kein Grund nicht zu upgraden.
- **Versionsleitfäden vor der ersten Änderung lesen** (4→5, 5→6, 6→7) und als Checkliste anwenden, nicht erst bei Fehlern.
- **Layout wählen:** Nutzt Projekt oder Dependencies die TypeScript-API, Side-by-Side (`typescript` → `@typescript/typescript6`, `@typescript/native` → `typescript@7`), sonst plain `typescript@7`.
- **Alle tsconfig- und `package.json`-Änderungen in einem Durchgang** anwenden: jede von check-ts7 gelistete Deklaration in place, `peerDependencies` auf `^7` weiten, tsconfig direkt auf Ziel-Layout, `@types/*` und TS-abhängige Tools aktualisieren.
- **Zielversion einmal installieren**, mit neuem `tsc` typechecken und Fehler beheben. Keine Zwischen-Majors installieren/bauen.
- **Verbotene Fixes:** kein `ignoreDeprecations`, kein `@ts-ignore`/`@ts-expect-error`/`@ts-nocheck`, kein `any` zum Stummschalten, kein Deaktivieren von Strict-Flags.
- **Usercode-Bugs:** Findet die neue Version einen eindeutigen Fehler, korrekt beheben. Ist die Absicht unklar, temporär `// @ts-ignore BUG: …` setzen, am Ende das `@ts-ignore` entfernen und die Erklärung stehen lassen; alle gefundenen Bugs im Bericht nennen.
- **Completion Gate** nach der letzten Änderung: (1) sauberer, lockfile-treuer Install; (2) installierte Compiler-Version bestätigen und check-ts7 erneut (muss problemlos sein); (3) alle Baseline-Befehle im ganzen Repo erneut laufen lassen und vergleichen; (4) jeder vorher grüne, jetzt rote Befehl wird behoben oder als expliziter Fehler des Upgrades berichtet — nicht „out of scope".
- **Abschlussbericht** immer: Start- und Endversion (aus `tsc --version`/Lockfile), Layout, Baseline vs. Final je Befehl, nennenswerte Edits, gefundene Usercode-Bugs (inkl. Angebot, `@ts-ignore` zu entfernen), jeder noch rote Gate mit Grund, ggf. was bis zur Zielversion fehlt.

## Fehler an TypeScript melden

- Zuerst FAQ, „tsc Security Properties" und CONTRIBUTING.md von TypeScript prüfen und nach Duplikaten suchen. Passt eine Antwort, mit dem Nutzer klären.
- Vor der Untersuchung mit dem Nutzer abklären, welche Untersuchungen geplant sind, und die Wahl zwischen Markdown-Entwurf und direktem Post anbieten.
- **Minimales Repro:** möglichst keine Dependencies (Definitionen inline), eine Datei, minimale Komplexität, sprechende Bezeichner (Intent lesbar halten). Bei mehr als wenigen Dateien Sample-Repo vorschlagen und Erlaubnis einholen.
- **Aktion** in menschlichen Verben beschreiben (z. B. „Signature Help in dieser Zeile aufrufen"), nicht als Shell-Skript. Repro vor dem Absenden erneut verifizieren.
- **Keine Root-Cause-Analyse und keinen Fix-Vorschlag** im Issue (nur bei PRs), außer mit guter Begründung (z. B. Performance-Profil).
- Kurz und knapp schreiben; nicht beschreiben, was etwas *nicht* ist.

## Pitfalls

- `npx tsc` ohne installierten Compiler → installiert das falsche npm-Paket `tsc`.
- `strict` nur in der Root-Config → Tests/Sekundär-Configs bleiben locker.
- `types` auf oberster Ebene der `exports`-Bedingung statt im Format-Zweig → falsche Auflösung.
- `default` vor `types` → `default` gewinnt, Typen werden ignoriert.
- `.d.ts`-Endung passt nicht zur JS-Endung (`.mjs` braucht `.d.mts`).
- `files`/`.npmignore`/`.gitignore` filtern die Deklarationen aus dem Tarball.
- `**/*.ts` als Glob verliert `.mts`, `.cts`, `.tsx`.
- `rootDir` über Paketgrenzen oder `../`-Includes → TS6307 und kaputte Referenzen.
- `isolatedDeclarations` aktiviert, aber Bundler-Pfad nicht mitgetestet.
- Snapshot-/API-Reports von Hand editieren oder Breaking-Guard umgehen.
- `@ts-ignore`/`any`/`skipLibCheck` als „Lösung" für Upgrade- oder Strict-Fehler.
- `--ignore-scripts` beim Packen als Release-Nachweis.
- Laufende Befehle als „bestanden" werten, obwohl sie noch laufen.

## Prüfliste

- [ ] Baseline (Build, Typecheck, Test, Lint) vor der Änderung festgehalten
- [ ] Package Manager, Node-Version und lokaler `tsc` geklärt
- [ ] Alle tsconfigs/Inputs erfasst (extends, references, Tests, Monorepo)
- [ ] Keine Prüfungen geschwächt (`strict`, `skipLibCheck`, `exclude`, `@ts-*`, `any`)
- [ ] Laufzeitverhalten unverändert; echte Bugs benannt und getestet
- [ ] Bei References: Paketgrenzen, alle Endungen, `tsc -b` clean + zweiter Build „up to date"
- [ ] Bei `isolatedDeclarations`: echter Build grün, API-Snapshots geprüft
- [ ] Bei Publish: alle Einstiegspunkte geroutet, Tarball enthält Deklarationen, `publint`/`attw` gelaufen
- [ ] Bei Update: check-ts7 sauber, Completion Gate gelaufen, Abschlussbericht vollständig
- [ ] Ergebnisdateien und Laufzeitverhalten geprüft, nicht nur Agentenbericht
- [ ] Abschlussbericht mit Pass/Fail/Nicht-gelaufen-Ledger und offenen Punkten
