---
tags:
  - adr
  - adr/0005
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Die Bibliothek erzeugt aus C#-Typen TypeScript, PHP und Python. Als vierte Zielsprache soll Rust dazukommen, damit ein Rust-Dienst dieselbe Typstruktur wie das Backend verwendet. Rust kennt keine Vererbung von Strukturen, keine Interfaces im Sinne von C#, kein `null` und keinen eigenen Typ für `decimal`.

## 2. Entscheidung

Rust wird als vierte Zielsprache über die bestehende Pipeline ergänzt: `Generator.Rust`, `RustGenerator`, `RustRenderer`, `RustTypeNameResolver` und Templates unter `Templates/Rust/SeparatedFiles/`. Sprachspezifisch gilt:

- Klassen, Structs und Records werden als `pub struct` mit `#[derive(Debug, Clone, Serialize, Deserialize)]` und `#[serde(rename_all = "camelCase")]` erzeugt.
- [[Glossar - Ubiquitous Language#Interface|Interface]] werden als `pub trait` mit Getter-Methoden erzeugt; jede Struktur erhält einen `impl`-Block.
- Vererbung wird durch Übernahme der Basisklasseneigenschaften in die Struktur abgebildet.
- [[Glossar - Ubiquitous Language#Nullable|Nullable]] Typen werden als `Option<T>` erzeugt.
- [[Glossar - Ubiquitous Language#Enum|Enum]] werden als `#[repr(i32)] pub enum` mit `serde_repr` erzeugt.
- Das [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] wird als `pub trait ICommand<T> {}` erzeugt.
- Jeder [[Glossar - Ubiquitous Language#Command|Command]] enthält `#[serde(rename = "$type")] pub type_name: String` und `to_json()` mit `$type` als erstem Feld.
- Der C#-Namensraum wird in snake_case als Modulpfad abgebildet; jeder Ordner erhält eine `mod.rs`, der [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] eine `lib.rs`.
- Der Konsument braucht die Crates `serde` mit `derive`, `serde_json` und `serde_repr`; der Generator erzeugt keine `Cargo.toml`.

## 3. Begründung

- Die Pipeline bleibt sprachneutral; Rust nutzt dieselbe Abhängigkeitsauflösung und dieselben Typ-Metadaten wie die anderen Sprachen.
- `Option<T>` und `serde` sind die üblichen Mittel in Rust für optionale Felder und JSON.
- `$type` als erstes Feld erhält die Deserialisierung in C# auch für JSON aus Rust.
- `mod.rs` und `lib.rs` sind die übliche Modulstruktur für eine Bibliothek.

## 4. Konsequenzen

- Die User Story `Rust-Generierung` liegt unter `Stories/Offen/` und beschreibt das Verhalten in AK-1 bis AK-29.
- Das Glossar enthält Rust-Bezüge in den Einträgen `Folder-Export`, `Command`, `Command-Interface`, `DTO`, `Enum`, `Generischer Typ`, `Generator`, `Interface`, `Namenskollision`, `Nullable`, `OneFile`, `SeparatedFiles` und `T4-Template`.
- Offene Punkte: `decimal` als `f64`, `rust_decimal::Decimal` oder `String`; Datums- und Zeittypen als `String` oder `chrono`; Traits mit Getter-Methoden oder Marker-Traits; Namensräume im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]]; Prüfung mit `cargo check`.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Rust nicht unterstützen | Rust-Dienste müssten die Typen von Hand pflegen |
| Vererbung über Traits abbilden | Aufwendig und für den Konsumenten schwerer lesbar als übernommene Eigenschaften |
| `decimal` als `String` | Verliert die Rechenbarkeit; die Entscheidung ist offen |
| Datums- und Zeittypen als `chrono`-Typen | Zusätzliche Abhängigkeit für den Konsumenten; die Entscheidung ist offen |

## 6. Verweise

- [[ADR-0002 - Mehrsprachigkeit durch Renderer]]
- [[Rust-Generierung - User Story]]
- [[Python-Generierung - User Story]]
