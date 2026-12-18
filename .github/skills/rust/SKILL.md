---
name: rust
description: >-
  Regeln für Rust-Arbeit: Cargo-Projekt einrichten, Edition und rust-version,
  Ownership und Borrowing, Fehler mit Result und Option, Traits und Generics,
  serde und serde_repr, Module mit mod.rs und lib.rs, rustfmt, clippy, cargo test
  und rustdoc. Anwenden bei Rust, Cargo, Cargo.toml, crate, Modul, mod.rs, lib.rs,
  .rs-Datei, Borrow Checker, Lifetime, Trait, Option, Result, serde, clippy,
  rustfmt, cargo check, cargo test, cargo clippy und Rust-Fehler.
---

# Rust

Diese Skill fasst die Regeln für die tägliche Rust-Arbeit zusammen. Sie orientiert sich an den Rust-Skills von `morganlinton/BeautifulRust` (`rust-best-practices`, `rust-review`, `rust-port`), die aus dem Google Rust Style Guide, den Rust API Guidelines, Effective Rust, Rust Design Patterns und den Pragmatic Rust Guidelines zusammengeführt sind.

## Wann aktivieren

- Der Nutzer sagt „Rust", „Cargo", „Cargo.toml", „crate", „Modul", „mod.rs", „lib.rs", „Borrow Checker", „Lifetime", „Trait", „Option", „Result", „serde", „clippy", „rustfmt", „cargo check", „cargo test".
- Eine `Cargo.toml`, `rustfmt.toml`, `clippy.toml` oder eine `.rs`-Datei wird angelegt oder geändert.
- Ein Build, Typecheck, Test oder Lint mit Rust läuft oder schlägt fehl.

## Grundregeln

- **Rust-Version zuerst prüfen:** `rustc --version`, `cargo --version` und die Anforderung in `Cargo.toml` (`edition`, `rust-version`). Ziel ist Edition 2021 oder neuer, sofern das Projekt nichts anderes verlangt.
- **Erst Baseline, dann ändern.** Vor jeder Änderung `cargo check`, `cargo clippy`, `cargo test` und `cargo fmt --check` laufen lassen und das Ergebnis festhalten.
- **Werkzeuge entscheiden lassen:** `rustfmt` für Formatierung, `clippy` für Idiome, der Compiler für Speichersicherheit. Aufmerksamkeit gehört dem Entwurf.
- **Keine Abkürzungen, die Prüfungen schwächen:** kein `#[allow(...)]` ohne Begründung, kein `unwrap()` oder `expect()` in Bibliothekscode, kein `unsafe` ohne Begründung, kein `#![deny(warnings)]` im Quelltext (neue Toolchains brechen den Build). Warnungen als Fehler in CI erzwingen: `cargo clippy -- -D warnings`.
- **Lint beheben statt stumm schalten.** Wenn ein Lint für eine Stelle wirklich falsch ist, `#[expect(clippy::name, reason = "...")]` am engsten Element nutzen; `#[allow]` nur in generiertem Code.
- **Laufzeitverhalten nicht ändern**, nur um Typen zu befriedigen. Echte Bugs klein und korrekt beheben, benennen und testen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Projekt einrichten

- `cargo new --lib <name>` für Bibliotheken, `cargo new <name>` für Programme.
- `Cargo.toml` mit `edition = "2021"` und `rust-version` pflegen; Abhängigkeiten mit `cargo add <crate>` ergänzen, nicht von Hand.
- Lints einmal in `Cargo.toml` unter `[lints]` oder `[workspace.lints]` konfigurieren, nicht mit verstreuten Crate-Attributen.
- `Cargo.lock` bei Programmen versionieren, bei Bibliotheken nicht.
- Keine Abhängigkeit ohne Grund; jede neue Crate ist Angriffsfläche und Buildzeit.

## Ownership und Borrowing

- **Eindeutige Eigentümerschaft bevorzugen.** `Rc`/`Arc` nur, wenn geteilte Eigentümerschaft Teil des Entwurfs ist; `RefCell`/`Mutex` nur bei innerer Veränderlichkeit. Sie verlagern die Prüfung von der Kompilierzeit in die Laufzeit.
- **Nicht klonen, damit der Borrow Checker aufhört zu meckern.** Zuerst: temporären Wert in ein `let` heben, Borrow mit einem Block verkürzen, Ausdruck in typisierte Zwischenwerte zerlegen, Feld mit `std::mem::take` oder `Option::take` herausziehen, große Struktur in kleinere aufteilen.
- **Allgemeinsten geliehenen Typ annehmen:** `&str` statt `&String`, `&[T]` statt `&Vec<T>`, `&T` statt `&Box<T>`, `Option<&T>` statt `&Option<T>`.
- **Eigentum nur nehmen, wenn nötig, dann by value.** Speichert oder verbraucht die Funktion das Argument, `T` nehmen statt `&T` mit `.clone()`.
- **Eigene Daten in Strukturen bevorzugen.** `String` und `Vec<u8>` statt `&'a T`, das jedem Container eine Lifetime aufzwingt.
- **`Rc`, `Arc`, `Box` und `RefCell` aus öffentlichen Signaturen heraushalten.** `&T`, `&mut T` oder `T` nehmen und den Aufrufer entscheiden lassen.

## Typen und API-Entwurf

- **Fehler mit `Result`, Abwesenheit mit `Option`.** Keine Sentinels wie `-1` oder `""`.
- **Ungültige Zustände nicht darstellbar machen:** Enums statt `bool`-Flags, Newtypes für Einheiten und IDs, prüfende Konstruktoren (`try_new`, `TryFrom`, `FromStr`).
- **Keine `bool`-Parameter in öffentlichen Signaturen.** Zwei Varianten als Enum oder zwei Methoden.
- **Benennung:** Typen, Traits und Enum-Varianten `UpperCamelCase`, Funktionen, Methoden, Module und lokale Variablen `snake_case`, Konstanten `SCREAMING_SNAKE_CASE`, Typparameter kurz (`T`, `R: Read`), Lifetimes kurz und klein.
- **Kein `get_`-Präfix an Getter:** `fn len(&self)`, `fn name(&self) -> &str`, `fn name_mut(&mut self)`. Wer `len()` anbietet, bietet auch `is_empty()` an.
- **Konvertierungen:** `as_` (kostenlos, Borrow zu Borrow), `to_` (teuer, Borrow zu Owned), `into_` (verbraucht `self`). `From`/`TryFrom` implementieren, nicht `Into`/`TryInto` direkt.
- **Konstruktoren:** `new` als primärer Weg, `with_capacity`/`new_with_foo` als Varianten, `try_new` für fehlbare Konstruktion, `from_foo` für Konvertierung. Ab drei optionalen Parametern oder bei Validierung einen Builder.
- **Standard-Traits früh ableiten:** `Debug` auf jedem öffentlichen Typ, `Clone`, `Copy` nur für kleine Typen, `PartialEq`/`Eq`, `PartialOrd`/`Ord`, `Hash` konsistent zu `Eq`, `Default`. `Display` für alles, was gelesen wird.
- **Keine ableitbaren Trait-Bounds an der Struktur:** `#[derive(Clone)] struct Good<T>`, nicht `struct Bad<T: Clone + Debug>`. Bounds gehören an die `impl`-Blöcke.
- **Sichtbarkeit privat als Standard.** Felder bleiben privat, außer die Struktur ist passive C-artige Daten. Erst `pub(crate)` oder `pub(super)`, dann `pub`.
- **Dokumentation mit `///`** auf öffentlichen Elementen; Beispiele in Doc-Kommentaren werden als Tests ausgeführt.

## Fehler durch Modellierung beheben

Bevorzugt in dieser Reihenfolge:

1. Präzise Typen: Enum mit Daten, Newtype, `Option`, `Result`, `NonZeroU32`.
2. An Grenzen validieren: `TryFrom`, `FromStr`, `try_new` für Eingaben von außen.
3. Fehler als eigener Typ mit `Display` und `std::error::Error`; in Anwendungscode `anyhow`-Stil erlaubt.
4. Borrow-Konflikte über kleinere Strukturen, `std::mem::take` oder Indizes lösen, nicht über Klone.
5. `unsafe` nur mit Begründung, `// SAFETY:`-Kommentar und Test.

## Qualitätssicherung

- **rustfmt** für Formatierung, Konfiguration in `rustfmt.toml`.
- **clippy** für Idiome: `cargo clippy --all-targets --all-features -- -D warnings`.
- **cargo test** für Unit- und Integrationstests; Doc-Tests laufen mit.
- **cargo doc --no-deps** für Bibliotheken, prüft defekte Doc-Links.
- Vor dem Abschluss `cargo fmt`, `cargo clippy`, `cargo test` und bei Bibliotheken `cargo doc --no-deps` laufen lassen.

## Module und Struktur

- Bibliothek: `src/lib.rs` als Wurzel, Module als Dateien oder Ordner mit `mod.rs`.
- Jeder Ordner mit Modulen hat eine `mod.rs` mit `pub use` für die Typen des Ordners und `pub mod` für Unterordner.
- Importe mit `use crate::...`; keine `use super::*` in öffentlichem Code.
- Ein Typ je Datei, Dateiname in snake_case passend zum Typnamen.

## serde

- `#[derive(Serialize, Deserialize)]` für Datentypen; `#[serde(rename_all = "camelCase")]` für JSON in C#-Schreibweise.
- Optionale Felder als `Option<T>`; `#[serde(skip_serializing_if = "Option::is_none")]` nur, wenn das Feld im JSON fehlen soll.
- Feldnamen mit Sonderzeichen über `#[serde(rename = "$type")]` abbilden.
- Enums mit Zahlenwerten über `serde_repr` (`#[derive(Serialize_repr, Deserialize_repr)]` mit `#[repr(i32)]`).
- Die Reihenfolge der Felder im JSON entspricht der Reihenfolge in der Struktur; das erste Feld steht zuerst.

## Pitfalls

- `unwrap()` oder `expect()` in Bibliothekscode → Panik beim Aufrufer; `Result` zurückgeben.
- `clone()` nur, um den Borrow Checker zu beruhigen → stille Kopie, spätere Änderungen gehen verloren.
- `&String` oder `&Vec<T>` als Parameter → unnötig eng; `&str` und `&[T]` nehmen.
- `#[derive(PartialEq)]` neben handgeschriebenem `Ord` → widerspricht dem std-Vertrag und stört `BTreeMap` und `sort`.
- `#![deny(warnings)]` im Quelltext → neue Toolchains brechen den Build; in CI erzwingen.
- `#[allow(...)]` ohne Begründung → Lint bleibt für immer stumm; `#[expect(..., reason = "...")]` nutzen.
- `Rc<RefCell<_>>` als Standardlösung → Prüfung zur Laufzeit statt zur Kompilierzeit.
- `unsafe` ohne `// SAFETY:`-Kommentar → nicht prüfbar.
- `mod.rs` fehlt → Unterordner wird nicht als Modul erkannt.
- `serde`-Derive ohne Feature `derive` → Compilerfehler.

## Prüfliste

- [ ] `rustc --version` und `edition`/`rust-version` geprüft
- [ ] Baseline (`cargo check`, `cargo clippy`, `cargo test`, `cargo fmt --check`) vor der Änderung festgehalten
- [ ] Kein `unwrap()`/`expect()` in Bibliothekscode, kein `unsafe` ohne Begründung
- [ ] Keine Prüfungen geschwächt (`#[allow]`, `#![deny(warnings)]`)
- [ ] Laufzeitverhalten unverändert; echte Bugs benannt und getestet
- [ ] `cargo fmt`, `cargo clippy -- -D warnings`, `cargo test` und `cargo doc --no-deps` grün
- [ ] Ergebnisdateien und Laufzeitverhalten geprüft, nicht nur Agentenbericht
