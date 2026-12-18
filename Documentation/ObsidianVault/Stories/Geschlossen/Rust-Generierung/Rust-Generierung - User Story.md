---
tags:
  - convert/to/Rust
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Rust-Generierung]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich Rust-Typen aus meinen C#-Typen erzeugen lassen, damit ein Rust-Dienst dieselbe Typstruktur wie das Backend verwendet und keine Typen von Hand gepflegt werden müssen.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` liest C#-Typen über [[Glossar - Ubiquitous Language#Reflection|Reflection]] aus und erzeugt daraus Rust-Code. Rust ist die vierte Zielsprache neben TypeScript, PHP und Python. Die Pipeline aus Typauswahl, [[Glossar - Ubiquitous Language#Typ-Abhängigkeit|Typ-Abhängigkeit]], [[Glossar - Ubiquitous Language#Typ-Metadaten|Typ-Metadaten]] und Dateierzeugung bleibt unverändert; sprachspezifisch sind nur der Renderer und das Typ-Mapping.

Voraussetzung ist Rust mit Edition 2021 oder neuer. Der Konsument braucht die Crates `serde` mit dem Feature `derive`, `serde_json` und `serde_repr` für die Enums. Der Generator erzeugt keine `Cargo.toml`; die Abhängigkeiten trägt der Konsument selbst ein.

Der Aufrufer wählt einen [[Glossar - Ubiquitous Language#Generierungsmodus|Generierungsmodus]], übergibt die [[Glossar - Ubiquitous Language#Request Command|Request Command]] und optional weitere Typen wie [[Glossar - Ubiquitous Language#DTO|DTO]], und erhält fertige Rust-Dateien für den [[Glossar - Ubiquitous Language#Zielordner|Zielordner]].

In Rust übernimmt der [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]] das Nachladen der Typen: `mod.rs` je Ordner mit `pub use` und `pub mod` für Unterordner, im Zielordner `lib.rs` als Index.

Der C#-Namensraum wird in Kleinschreibung mit Unterstrichen als Modulpfad abgebildet: `ATK.TypeForge.Sample.Contracts` wird zu `atk::type_forge::sample::contracts` und zum Ordner `atk/type_forge/sample/contracts`. Die Ordnerstruktur entspricht der Schreibweise des Namensraums in snake_case.

Rust kennt keine Vererbung von Strukturen. Die Eigenschaften der Basisklasse werden deshalb in die abgeleitete Struktur übernommen. [[Glossar - Ubiquitous Language#Interface|Interface]] werden als Traits mit Getter-Methoden erzeugt; jede Struktur erhält einen `impl`-Block für die Traits, die sie implementiert.

Jeder Command enthält das Feld `type_name` mit dem Typnamen für die JSON-Deserialisierung in C#, zum Beispiel `ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample`. Das Feld trägt `#[serde(rename = "$type")]` und steht als erstes Feld der Struktur. Der Command implementiert `to_json()`, das JSON mit `$type` als erstem Feld liefert. So kann der C#-ModelBinder das Command bei der Kommunikation wieder deserialisieren, auch wenn das JSON von Rust kommt.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt die Zielsprache: `new Generator().Rust`.
2. Der Aufrufer wählt den Modus: [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] oder [[Glossar - Ubiquitous Language#OneFile|OneFile]].
3. Der Aufrufer setzt den Namen des [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]], das Filter-Interface für Request Commands und den Rückgabetyp der Commands.
4. Der Aufrufer übergibt die Command-Typen und optional weitere Typen.
5. Der Generator löst alle Abhängigkeiten rekursiv auf und ergänzt sie.
6. Der Generator erzeugt die Typ-Metadaten und entfernt Dubletten.
7. Der Generator rendert den Rust-Code über den Rust-Renderer.
8. Der Aufrufer schreibt die Dateien in den Zielordner.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Einstieg erfolgt über `new Generator().Rust`. |
| AK-2 | Der Aufrufer wählt den Modus über `OneFile()` oder `SeparatedFiles()`. |
| AK-3 | Nur nicht abstrakte Klassen, die das Filter-Interface implementieren, werden als [[Glossar - Ubiquitous Language#Command|Command]] erkannt. |
| AK-4 | Der Name des Command-Interface ist über `SetRequestCommandInterfaceNameForGeneratedCommands` setzbar; ohne Angabe lautet er `ICommand`. |
| AK-5 | Das Command-Interface wird als `pub trait ICommand<T> {}` mit dem Typparameter `T` erzeugt. |
| AK-6 | Jeder Command wird als `pub struct X` mit `#[derive(Debug, Clone, Serialize, Deserialize)]` und `impl ICommand<bool> for X {}` erzeugt; der Rückgabetyp steht im Kommentar `// implements ICommand<bool>`. |
| AK-7 | Command-Eigenschaften sind `Option<T>`, zum Beispiel `pub user_id: Option<String>`. |
| AK-8 | Jede Datei beginnt mit dem Warnhinweis `// Auto-generated from C# code` und den nötigen `use`-Anweisungen. |
| AK-9 | Alle von Commands und weiteren Typen erreichbaren Abhängigkeiten werden automatisch ergänzt. |
| AK-10 | Einfache Werttypen, `Guid`, `DateTime`, `Nullable` und Sammlungen gelten nicht als Abhängigkeit. |
| AK-11 | [[Glossar - Ubiquitous Language#Nullable|Nullable]] Typen werden als `Option<T>` erzeugt, zum Beispiel wird `int?` zu `Option<i32>`. |
| AK-12 | Zahlen werden zu `i8`, `i16`, `i32`, `i64`, `u8`, `u16`, `u32`, `u64`, `f32` oder `f64`, Zeichenketten, `char`, `Guid`, `DateTime`, `DateOnly`, `TimeSpan` und `DateTimeOffset` zu `String`, `bool` zu `bool`, `object` zu `serde_json::Value`. |
| AK-13 | `IEnumerable<T>` und `List<T>` werden zu `Vec<T>`. |
| AK-14 | `Dictionary<K,V>` wird zu `HashMap<K, V>`. |
| AK-15 | [[Glossar - Ubiquitous Language#Generischer Typ|Generischer Typ]] behalten ihre Typparameter, zum Beispiel `PaginationResponse<T>` und `Vec<T>`. |
| AK-16 | [[Glossar - Ubiquitous Language#Enum|Enum]] werden als `#[repr(i32)] pub enum X` mit Einträgen in der Form `Name = Wert` und `#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize_repr, Deserialize_repr)]` erzeugt, zum Beispiel `pub enum UserRole`. |
| AK-17 | Klassen, Structs und Records werden als `pub struct` mit `#[derive(Debug, Clone, Serialize, Deserialize)]` und `#[serde(rename_all = "camelCase")]` erzeugt; [[Glossar - Ubiquitous Language#Interface|Interface]] werden als `pub trait` mit Getter-Methoden erzeugt. |
| AK-18 | Vererbung wird durch Übernahme der Basisklasseneigenschaften in die Struktur abgebildet; Interfaces werden als `impl`-Blöcke ergänzt. |
| AK-19 | XML-Dokumentation der C#-Typen wird als `///`-Kommentar über den Typ übernommen. |
| AK-20 | Im Modus OneFile enthält eine Datei Warnhinweis, die nötigen `use`-Anweisungen für `std::collections::HashMap`, `serde` und `serde_repr`, Command-Interface, Enums, Commands und übrige Typen in dieser Reihenfolge; es gibt keine `use crate::...`-Importe. |
| AK-21 | Im Modus SeparatedFiles erhält jeder Typ eine eigene Datei mit der Endung `.rs` im Ordner seines Namensraums in snake_case, zum Beispiel `atk/type_forge/sample/contracts/user.rs`. |
| AK-22 | Im Modus SeparatedFiles erhält jeder Ordner eine `mod.rs` mit `pub use` für die Typen des Ordners und `pub mod` für Unterordner; der Zielordner erhält eine `lib.rs` als [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]]. |
| AK-23 | Im Modus SeparatedFiles enthält jede Datei die nötigen `use crate::...`-Importe für alle referenzierten Typen und den Warnhinweis. |
| AK-24 | Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] erhält der zweite Typ einen Zähler als Suffix im Dateinamen, zum Beispiel `user_roles_4.rs`, und die `mod.rs` exportiert ihn unter dem ursprünglichen Namen `UserRoles`. |
| AK-25 | Im Modus SeparatedFiles kann der Zielordner vor dem Schreiben geleert werden. |
| AK-26 | Jede generierte Datei enthält den Hinweis `Auto-generated from C# code`. |
| AK-27 | Jeder Command enthält das Feld `#[serde(rename = "$type")] pub type_name: String` mit dem Typnamen, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann. |
| AK-28 | Jeder Command enthält `to_json()`, das JSON mit `$type` als erstem Feld liefert. |
| AK-29 | `$type` ist das erste Feld im JSON, weil der ModelBinder den Typnamen zuerst liest. |

## 5. Nicht-Ziele

- Keine Laufzeit-Konvertierung von Daten zwischen C# und Rust.
- Keine Analyse von C#-Quelltext; die Typen müssen geladen sein.
- Keine Auflösung von Methoden als Abhängigkeit; Methoden sind standardmäßig aus.
- Keine Erzeugung von `Cargo.toml` oder `Cargo.lock` für den Konsumenten.
- Keine Formatierung oder Prüfung des erzeugten Rust-Codes mit `rustfmt` oder `clippy`.
- Keine Umbenennung der C#-Typen.
- Keine Abbildung von Vererbung über Traits; Basisklasseneigenschaften werden übernommen.
- Keine asynchronen Typen und keine Lebenszeiten.

## 6. Offene Punkte

- `decimal` hat in Rust keinen eigenen Typ; die Abbildung auf `f64` verliert Präzision. Eine Abbildung auf `rust_decimal::Decimal` oder `String` steht aus.
- `DateTime`, `DateTimeOffset` und `DateOnly` werden als `String` abgebildet; eine Abbildung auf `chrono`-Typen steht aus.
- Interfaces als Traits mit Getter-Methoden erfordern einen `impl`-Block je Struktur; ob Marker-Traits genügen, steht aus.
- Im Modus OneFile können Typen aus verschiedenen Namensräumen denselben Namen haben; eine Lösung (Suffix oder Import-Alias) steht aus.
- Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] wird nur die Datei umbenannt, nicht der Strukturname; Import-Aliase sind noch nicht umgesetzt.
- Eine Prüfung mit `cargo check` steht aus, weil lokal keine Rust-Toolchain installiert ist.
