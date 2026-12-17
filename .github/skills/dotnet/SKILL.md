---
name: dotnet
description: >-
  Regeln für .NET/C#-Arbeit: dateibasierte C#-Apps mit dem .NET CLI (dotnet file.cs,
  #:package, #:property, #:project, #:ref, #:include/#:exclude, #:sdk), P/Invoke und
  LibraryImport für native C/C++-Bibliotheken (Signaturen, String-Marshalling,
  Speicher-Lebensdauer, SafeHandle, plattformübergreifend) sowie NuGet Trusted
  Publishing (OIDC) in GitHub Actions. Anwenden bei .NET, dotnet, C#, csharp,
  dateibasierte App, file-based app, P/Invoke, DllImport, LibraryImport, native
  Interop, NuGet, Trusted Publishing, OIDC, NuGet/login, dotnet pack, dotnet nuget push.
---

# .NET Core

Diese Skill fasst die Regeln für die tägliche .NET/C#-Arbeit zusammen. Sie
orientiert sich an den .NET-Skills von `dotnet/skills` (Bundle „.NET Core Skills").

## Wann aktivieren

- Der Nutzer sagt „.NET", „dotnet", „C#", „csharp", „dateibasierte App", „P/Invoke", „DllImport", „LibraryImport", „NuGet", „Trusted Publishing", „OIDC".
- Eine `.cs`-Datei, `.csproj`, `Directory.Build.props`, ein Publish-Workflow oder eine NuGet-Konfiguration wird angelegt oder geändert.
- Ein `dotnet`-Befehl (`build`, `run`, `pack`, `nuget push`) läuft oder schlägt fehl.

## Grundregeln

- **SDK-Version zuerst prüfen:** `dotnet --version` (inkl. Feature-Band). Dateibasierte Apps brauchen .NET 10+, `#:include`/`#:exclude` und transitive Direktiven SDK 10.0.300+.
- **Lokale Tools und echte Befehle nutzen**, nicht raten. Build, Test und Pack vor und nach der Änderung laufen lassen.
- **Laufende Befehle zu Ende bringen.** Terminal-ID, Teilausgabe oder Prompt sind „ausstehend", nie „bestanden".
- **Keine Abkürzungen, die Prüfungen schwächen:** keine Warnungen per `NoWarn` verstecken, keine Analyzer abschalten, keine `unsafe`-Blöcke ohne Grund, keine `IntPtr`-Rohwerte aus der Interop-Schicht entweichen lassen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Dateibasierte C#-Apps

Für schnelle C#-Experimente, Prototypen und kleine Utilities **ohne `.csproj`**.

### Wann nicht

- Sprachunabhängige Wegwerf-Skripte, Shell-/Python-/PowerShell-Automatisierung.
- Vollständiges Projekt, Solution-Integration oder Projekt-Referenzen in einer bestehenden App.
- Arbeit innerhalb einer bestehenden .NET-Solution.
- Die App ist groß genug für `.csproj`, Build-Anpassung, Tests oder Publish-Konfiguration.

### Ablauf

1. **SDK prüfen:** `dotnet --version`. Unter .NET 10 → Fallback mit temporärem Konsolenprojekt (`dotnet new console -o . --force`, `Program.cs` ersetzen, `dotnet run`, danach Ordner löschen).
2. **Datei anlegen:** Einstiegs-`.cs` mit Top-Level-Statements, **außerhalb** eines Projektordners (sonst Konflikt mit `.csproj`).
   - `using`-Direktiven oben (nach `#!` und `#:`-Direktiven).
   - Typdeklarationen (Klassen, Records, Enums) nach den Top-Level-Statements.
3. **Ausführen:** `dotnet hello.cs` (baut und läuft, gecacht). Argumente nach `--`: `dotnet hello.cs -- arg1 "multi word arg"`.
4. **Direktiven** (alle beginnen mit `#:`, stehen ganz oben nach optionalem Shebang, vor `using`/Code):

| Direktive | Zweck | Beispiel |
|---|---|---|
| `#:package` | NuGet-Paket | `#:package Humanizer@2.14.1` (`@*` = neueste, `@*-*` = Pre-Release) |
| `#:property` | MSBuild-Property | `#:property AllowUnsafeBlocks=true` |
| `#:project` | Projekt-Referenz | `#:project ../MyLibrary/MyLibrary.csproj` |
| `#:ref` | Andere dateibasierte App als eigene Assembly | `#:ref ../Shared/Formatter.cs` |
| `#:sdk` | SDK wählen | `#:sdk Microsoft.NET.Sdk.Web` |
| `#:include` / `#:exclude` | Mehrdatei-App (SDK 10.0.300+) | `#:include Helpers.cs`, `#:exclude Models/Generated/*.cs` |

- `#:property`-Syntax: `PropertyName=Value`, keine Leerzeichen um `=`, keine Anführungszeichen. Häufig: `AllowUnsafeBlocks=true`, `PublishAot=false`, `NoWarn=CS0162;CS0219`, `LangVersion=preview`, `InvariantGlobalization=false`.
- `#:ref`: referenzierte Datei wird als eigenes virtuelles Projekt gebaut; Bibliothek ohne Top-Level-Statements braucht `#:property OutputType=Library`; öffentliche Member für Zugriff; transitiv; Pfade relativ zur deklarierenden Datei. Ggf. `#:property ExperimentalFileBasedProgramEnableRefDirective=true`.
- `#:include`/`#:exclude`: Einstiegsdatei enthält Top-Level-Statements, Deklarationen in inkludierten `.cs`-Dateien. Enge Globs bevorzugen. Direktiven in inkludierten Dateien werden mitverarbeitet. Doppelte `#:package`/`#:property`/`#:sdk`/`#:include`/`#:exclude` vermeiden. Bei `#:include` Shebang `#!/usr/bin/env dotnet` in die Einstiegsdatei (Unix), LF ohne BOM.
- **Native AOT ist bei dateibasierten Apps standardmäßig aktiv.** Reflection-basiertes `JsonSerializer.Serialize<T>` scheitert zur Laufzeit → source-generiertes JSON mit `JsonSerializerContext` nutzen.
- **Unix-Shebang:** `#!/usr/bin/env dotnet` als erste Zeile, `chmod +x hello.cs`, `./hello.cs`. LF-Zeilenenden, kein BOM.
- **Aufräumen:** Dateien entfernen; Cache leeren mit `dotnet clean hello.cs`.
- **In Projekt umwandeln:** `dotnet project convert hello.cs`.

### Pitfalls

- `.cs`-Datei liegt in einem Ordner mit `.csproj` → außerhalb verschieben oder `dotnet run --file file.cs`.
- `#:package` ohne Version → Version angeben oder `@*`.
- Direktiven nach C#-Code → müssen ganz oben stehen.
- Helferdatei wird nicht kompiliert → `#:include Helper.cs` ergänzen.
- Geteilte Datei braucht Assembly-Grenze → `#:ref` statt `#:include`.
- Breiter Include zieht Unerwünschtes → enge Muster + `#:exclude`.
- Reflection-JSON scheitert → `JsonSerializerContext`.
- Unerwartetes Build-Verhalten → dateibasierte Apps erben `global.json`, `Directory.Build.props`, `Directory.Build.targets`, `nuget.config` aus Elternordnern; ggf. in isolierten Ordner verschieben.

## P/Invoke und LibraryImport

Native C/C++-Bibliotheken aus .NET aufrufen. Falsche Signaturen, kaputte Strings und geleakter/freigegebener Speicher sind die häufigsten Ursachen für Abstürze, stille Datenkorruption oder Access Violations.

### Wann nicht

- COM-Interop, C++/CLI-Mixed-Mode-Assemblies, reiner Managed-Code ohne native Abhängigkeiten.
- Bestehendes `DllImport` **nicht** zu `LibraryImport` migrieren, außer der Nutzer will es oder AOT/Trimming ist explizit gefordert.
- Kein CsWin32 empfehlen, außer Ziel sind Win32-APIs.
- Keine Callbacks erzeugen, außer die native API braucht Funktionszeiger.
- Review-Anfrage → Validierungs-Checkliste nutzen, funktionierenden Code nicht neu schreiben.

### Eingaben

| Eingabe | Pflicht | Beschreibung |
|---|---|---|
| Nativer Header/Doku | Ja | C/C++-Signaturen, Structs, Calling Conventions |
| Zielframework | Ja | Bestimmt `DllImport` vs. `LibraryImport` |
| Zielplattformen | Empfohlen | Beeinflusst Typgrößen (`long`, `size_t`) und Bibliotheksnamen |
| Speicher-Eigentümerschaft | Ja | Wer allokiert und wer gibt frei |

**Header schlägt Doku:** Weichen Doku und Header ab, immer dem Header vertrauen.

### Ablauf

1. **DllImport oder LibraryImport wählen:**

| Aspekt | `DllImport` | `LibraryImport` (.NET 7+) |
|---|---|---|
| Mechanismus | Runtime-Marshalling | Source-Generator (Compile-Zeit) |
| AOT/Trim-sicher | Nein | Ja |
| String-Marshalling | `CharSet` | `StringMarshalling` |
| Fehlerbehandlung | `SetLastError` | `SetLastError` |
| Verfügbarkeit | .NET Framework 1.0+ | nur .NET 7+ |

   .NET Framework → immer `DllImport`. .NET 7+ → für neuen Code `LibraryImport` bevorzugen. Native AOT → nur `LibraryImport`.

2. **Native Typen auf .NET abbilden** (die gefährlichsten Zuordnungen):

| C/Win32 | .NET | Grund |
|---|---|---|
| `long` | **`CLong`** | 32 Bit Windows, 64 Bit Unix; mit `LibraryImport` `[assembly: DisableRuntimeMarshalling]` nötig |
| `size_t` | `nuint`/`UIntPtr` | Pointer-groß; nie `ulong` |
| `BOOL` (Win32) | `int` | 4 Bytes, nicht `bool` |
| `bool` (C99) | `[MarshalAs(UnmanagedType.U1)] bool` | 1-Byte-Marshal nötig |
| `HANDLE`, `HWND` | `SafeHandle` | statt rohem `IntPtr` |
| `LPWSTR`/`wchar_t*` | `string` | UTF-16 Windows; in plattformübergreifendem Code meiden |
| `LPSTR`/`char*` | `string` | Encoding explizit angeben |

   - ❌ Nie `int`/`long` für C `long` — immer `CLong`.
   - ❌ Nie `ulong` für `size_t` — Stack-Korruption auf 32 Bit.
   - ❌ Nie `bool` ohne `MarshalAs` — Standardgröße ist falsch.

3. **Deklaration schreiben:** `EntryPoint` setzen, wenn der Managed-Name vom nativen Export abweicht. Calling Convention nur bei Windows x86 (32 Bit) nötig (`Cdecl`/`StdCall`); auf x64/ARM/ARM64 gibt es nur eine. Bei x86-Ziel (z. B. `<PlatformTarget>x86</PlatformTarget>`, `win-x86`) explizit setzen und dem Entwickler melden.
   - `DllImport`: `[DllImport("mylib", CallingConvention = CallingConvention.Cdecl)]`
   - `LibraryImport`: `[LibraryImport("mylib")]` + `[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]`

4. **Strings korrekt behandeln:**
   - Encoding der nativen Funktion kennen — es gibt keinen sicheren Default.
   - Windows-APIs: immer die `W`-Variante (UTF-16); `A` nur mit Grund und explizitem ANSI.
   - Plattformübergreifende C-Bibliotheken: meist UTF-8.
   - Encoding explizit angeben, nie `CharSet.Auto`.
   - Kein `StringBuilder` für Output-Buffer.
   - **Lebensdauer:** Gemarshallte Strings werden nach dem Aufruf freigegeben. Speichert nativer Code den Zeiger, muss die Lebensdauer manuell verwaltet werden (Windows/.NET Framework: `CoTaskMemAlloc`/`CoTaskMemFree`; sonst `NativeMemory`; ggf. eigener Allokator der Bibliothek).

5. **Speicher-Eigentümerschaft festlegen** — genau eine Seite besitzt, beide sind sich einig:
   - **Modell 1 (sicher):** Aufrufer allokiert und gibt frei (`Span<byte>`/`stackalloc`).
   - **Modell 2:** Callee allokiert, Aufrufer gibt mit **der Free-Funktion der Bibliothek** frei (`try/finally`).
   - **Modell 3:** Handle-basiert → `SafeHandle`.
   - ❌ Nie mit falschem Allokator freigeben (`Marshal.FreeHGlobal` auf `malloc`-Speicher = Heap-Korruption).
   - Pinning: synchron `fixed`, asynchron `GCHandle.Alloc(..., Pinned)` bis zum Abschluss, dann `Free()`.

6. **`SafeHandle` für native Handles** — rohes `IntPtr` leakt bei Exceptions und schützt nicht vor Double-Free. `SafeHandleZeroOrMinusOneIsInvalid` ableiten, privaten parameterlosen Konstruktor behalten (Marshalling braucht ihn), `ReleaseHandle()` überschreiben, `IsInvalid` prüfen, `using` nutzen.

7. **Fehler behandeln:** `SetLastError = true` setzen, wenn die native API den OS-Last-Error liefert, und mit `Marshal.GetLastPInvokeError()` abrufen (z. B. `Win32Exception`). HRESULT-APIs mit `Marshal.ThrowExceptionForHR(hr)`.

8. **Callbacks (nur wenn nötig):**
   - Bevorzugt (.NET 8+): `[UnmanagedCallersOnly]` — statisch, darf keine Exceptions nach native werfen, nur blittable Parameter; Funktionszeiger `delegate* unmanaged<...>`.
   - Fallback: Delegate mit Rooting (statisches Feld), sonst GC-Absturz. `GC.KeepAlive(callback)` bei `Marshal.GetFunctionPointerForDelegate`, da der Zeiger den Delegate nicht rootet.

### Plattformübergreifendes Laden

- Trivial: Plattform-Namenskonvention nutzen (`mylib` → `mylib.dll`/`libmylib.so`/`libmylib.dylib`).
- Einfach: `#if WINDOWS`/`LINUX`/`MACOS` — nur bei OS-spezifischem TFM definiert; bei portablen TFMs (`net8.0`) nicht.
- Komplex: `NativeLibrary.SetDllImportResolver` mit `OperatingSystem.IsWindows()`/`IsMacOS()` (bzw. `RuntimeInformation.IsOSPlatform` für netstandard2.0).
- `CLong`/`CULong` für C `long`/`unsigned long`; mit `LibraryImport` `[assembly: DisableRuntimeMarshalling]`.

### Migration DllImport → LibraryImport

1. Enthaltende Klasse `partial`, Methode `static partial`.
2. `[DllImport]` → `[LibraryImport]`.
3. `CharSet` → `StringMarshalling`.
4. `SetLastError = true` erhalten, wo nötig.
5. `CallingConvention` entfernen, außer Windows x86.
6. Bauen und `SYSLIB1054`–`SYSLIB1057` beheben. Analyzer aktivieren: `<EnableTrimAnalyzer>true</EnableTrimAnalyzer>`, `<EnableAotAnalyzer>true</EnableAotAnalyzer>`.

### Tooling

- Win32: `Microsoft.Windows.CsWin32` (source-generiert aus Metadaten, `NativeMethods.txt`).
- WinRT: `Microsoft.Windows.CsWinRT`.
- Objective-C (macOS/iOS): Objective Sharpie.

### Validierung

- [ ] Jede Signatur entspricht exakt dem nativen Header (Typen, Größen)
- [ ] Calling Convention nur bei Windows x86 gesetzt
- [ ] String-Encoding explizit, kein `CharSet.Auto`
- [ ] Speicher-Eigentümerschaft dokumentiert und passend (wer allokiert, wer gibt frei, womit)
- [ ] `SafeHandle` für alle nativen Handles, kein rohes `IntPtr` nach außen
- [ ] Callback-Delegates gerootet
- [ ] `SetLastError = true`, wo die API Last-Error liefert
- [ ] Struct-Layout passt (Packing, Alignment, Feldreihenfolge)
- [ ] `CLong`/`CULong` für C `long`/`unsigned long`; mit `LibraryImport` `DisableRuntimeMarshalling`
- [ ] Kein `bool` ohne `MarshalAs` (`UnmanagedType.Bool` 4 Byte oder `UnmanagedType.U1` 1 Byte)
- [ ] Build mit Interop-Analyzern ohne `SYSLIB1054`–`SYSLIB1057`
- [ ] `Marshal.SizeOf<T>()` == natives `sizeof` für jeden Struct
- [ ] Round-Trip-Test mit bekannten Eingaben
- [ ] Test mit Nicht-ASCII-Strings

## NuGet Trusted Publishing (OIDC)

Ersetzt langlebige API-Keys durch kurzlebige OIDC-Tokens in GitHub Actions. Gilt nur für nuget.org (nicht private Feeds/Azure Artifacts).

### Sicherheitsregeln

- **Bail-out:** Scheitert eine Phase nach einem Fix-Versuch an Infrastruktur/Auth, stoppen und den Nutzer fragen. Nicht in Umgebungsproblemen loopen.
- **Nie ohne Bestätigung löschen/überschreiben:** API-Key-Secrets entfernen, Tags/Releases löschen, Workflow-Schritte entfernen, Package-IDs ändern. NuGet-Package-IDs sind permanent.
- **Alten API-Key erst löschen, wenn Trusted Publishing verifiziert ist** — Einbahnstraße.

### Ablauf

**Greenfield-Fast-Path:** Ein packbares Projekt, kein bestehender Publish-Workflow → Workflow sofort erstellen, nuget.org-Policy-Hinweis, lokale Pack-Empfehlung und Dateinamen-Warnung in einer Antwort. Die Phasen unten für komplexe/Migrations-Fälle.

1. **Assess** (vor jeder Änderung berichten):
   - Packbare Projekte in `.csproj` **und `Directory.Build.props`** finden und klassifizieren (frühere Treffer gewinnen): `PackageType=Template` → Template; `PackageType=McpServer` → MCP-Server (auch Dotnet-Tool); `PackAsTool=true` → Dotnet-Tool; Class Library (`IsPackable=true` oder kein `OutputType`) → Library; `OutputType=Exe` + `IsPackable=true` → Application-Package; `OutputType=Exe` ohne beides → nicht packbar (fragen).
   - Struktur prüfen: alle brauchen `PackageId`, `Version`; Tool braucht `PackAsTool` (+ `ToolCommandName` empfohlen); MCP-Server braucht `PackageType=McpServer` und `.mcp/server.json` im Paket; Template braucht `PackageType=Template` und `.template.config/template.json`.
   - Bestehende Publish-Workflows in `.github/workflows/` suchen (`dotnet nuget push`, `nuget push`, `dotnet pack`).
   - Versionskonsistenz bei MCP-Servern: `<Version>` == `server.json` (`version` und `packages[].version`).
   - Befunde berichten; Lücken nur nach `ask_user` in Projektdateien beheben.

2. **Lokale Verifikation** (immer erwähnen, auch wenn verschoben):
   - `dotnet pack -c Release -o ./artifacts` → `.nupkg` entsteht.
   - Tools/MCP-Server: aus `./artifacts` installieren, `--help` laufen lassen, deinstallieren.
   - Libraries: `.nupkg`-Inhalt prüfen (es ist ein Zip).

3. **nuget.org-Policy** (Nutzer handelt, exakte Werte vorgeben):
   - Repo-Owner, Repo-Name und **exakten Workflow-Dateinamen** bestimmen (nur Dateiname, kein Pfad; case-insensitive; nicht das `name:`-Feld).
   - Nutzer zu `nuget.org/account/trustedpublishing` → **Add policy** führen: Repository Owner, Repository, Workflow File (`{filename}.yml`), Environment (`release`, nur wenn der Workflow `environment:` nutzt).
   - Policy-Eigentümer: Einzelkonto oder Organisation (Org-Policies gelten für alle Pakete der Org). Private Repos: Policy 7 Tage „temporarily active", danach permanent nach erstem erfolgreichen Publish.
   - GitHub Environment `release` empfehlen (Secret-Scoping + Approval-Gate): Settings → Environments → New environment → `release`; Secret `NUGET_USER` = nuget.org-Benutzername (nicht E-Mail).
   - **Vor Bestätigung der Policy** nicht zum Entfernen alter Keys/Secrets oder zum Ausführen/Publizieren auffordern. Workflow-Datei darf vorher gezeigt/entworfen werden.

4. **Workflow** (immer erstellen oder in der Antwort zeigen):
   - **Greenfield:** `publish.yml` aus der Vorlage erstellen; .NET-Version, Projektpfad, Environment anpassen; `id-token: write` und `NuGet/login@v1` explizit nennen.
   - **Migration** (bestehender API-Key-Workflow), in place:
     - Job: `environment: release`, `permissions: { id-token: write, contents: read }` (`id-token: write` ist Pflicht, sonst 403).
     - Login-Schritt vor Push: `uses: NuGet/login@v1`, `with: user: ${{ secrets.NUGET_USER }}`, `id: login`.
     - Push: `--api-key ${{ steps.login.outputs.NUGET_API_KEY }} --skip-duplicate`.
     - Verifizieren: Publish auslösen, Paket auf nuget.org prüfen.

### Troubleshooting

| Problem | Ursache | Fix |
|---|---|---|
| `NuGet/login` 403 | `id-token: write` fehlt | Job-Permissions ergänzen |
| „no matching policy" | Workflow-Dateiname passt nicht | Exakten Dateinamen auf nuget.org prüfen |
| Push unauthorized | Paket gehört nicht dem Policy-Konto | Policy-Eigentümer prüfen |
| Token abgelaufen | Login >1 h vor Push | `NuGet/login` näher an den Push |
| „temporarily active" | Privates Repo, erster Publish ausstehend | Innerhalb 7 Tagen publizieren |
| `already_exists` | Gleiche Version erneut | `--skip-duplicate` |
| GitHub Release 422 | Doppeltes Release für Tag | Konflikt-Release löschen (vorher bestätigen) |
| Re-Run nutzt falsches YAML | `gh run rerun` spielt YAML des Original-Commits ab | Hindernis entfernen, neu laufen lassen — nie neu taggen |

## Pitfalls

- Dateibasierte App in einem Ordner mit `.csproj` → Konflikt.
- `#:include`/`#:exclude` auf SDK 10.0.100/10.0.200 → nicht unterstützt (erst 10.0.300+).
- Reflection-JSON in dateibasierter App → AOT-Fehler zur Laufzeit.
- `int`/`long` für C `long`, `ulong` für `size_t`, `bool` ohne `MarshalAs` → Speicherkorruption.
- `CharSet.Auto` oder fehlendes Encoding → kaputte Strings.
- Falscher Allokator beim Freigeben → Heap-Korruption.
- Rohes `IntPtr` statt `SafeHandle` → Leak/Double-Free.
- Nicht gerooteter Callback-Delegate → GC-Absturz.
- `CallingConvention` auf x64/ARM gesetzt → unnötig; auf x86 vergessen → Absturz.
- `id-token: write` fehlt → `NuGet/login` 403.
- Workflow-`name:` statt Dateiname in der Policy → „no matching policy".
- Alten API-Key vor Verifikation löschen → Einbahnstraße.
- `NUGET_USER` mit E-Mail statt Profilname → Login schlägt fehl.

## Prüfliste

- [ ] `dotnet --version` geprüft (Feature-Band für `#:include`/`#:exclude`)
- [ ] Dateibasierte App außerhalb von Projektordnern, Direktiven ganz oben, Aufräumen geplant
- [ ] P/Invoke: Header als Wahrheit, Typgrößen korrekt (`CLong`, `nuint`, `MarshalAs`), Encoding explizit
- [ ] P/Invoke: Speicher-Eigentümerschaft dokumentiert, `SafeHandle`, Callbacks gerootet, `SetLastError` gesetzt
- [ ] P/Invoke: Interop-Analyzer ohne `SYSLIB1054`–`SYSLIB1057`, Struct-Größen geprüft, Round-Trip + Nicht-ASCII getestet
- [ ] NuGet: packbare Projekte klassifiziert, `PackageId`/`Version` vorhanden, lokales `dotnet pack` geprüft
- [ ] NuGet: Policy mit exaktem Workflow-Dateinamen, `id-token: write`, `NuGet/login@v1`, `NUGET_USER` = Profilname
- [ ] NuGet: alter API-Key erst nach verifiziertem Publish entfernt
- [ ] Ergebnisdateien und Laufzeitverhalten geprüft, nicht nur Agentenbericht
