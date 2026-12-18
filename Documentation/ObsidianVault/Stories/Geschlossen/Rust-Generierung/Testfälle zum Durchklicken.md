---
tags:
  - convert/to/Rust
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Rust-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich Rust-Typen aus meinen C#-Typen erzeugen lassen, damit ein Rust-Dienst dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Rust-Generierung - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-29 |
| TF-2 | `RustGeneratorTests.GenerateWithOneFileGeneratorWorks` ausführen | Der erzeugte Text enthält den Warnhinweis, `pub trait ICommand<T> {}`, `pub enum UserRole`, `pub struct ChangeUserRoleRequestCommand`, `// implements ICommand<bool>`, `#[serde(rename = "$type")]`, `to_json()` und den `///`-Kommentar des Commands. | AK-5, AK-6, AK-8, AK-16, AK-19, AK-20, AK-27, AK-28 |
| TF-3 | `RustGeneratorTests.GenerateWithSeparatedFilesGeneratorWorks` ausführen | Es entstehen Dateien mit der Endung `.rs`, je Ordner eine `mod.rs` und im Zielordner eine `lib.rs`. | AK-21, AK-22 |
| TF-4 | `RustGeneratorTests.GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames` ausführen | Bei Namenskollision entsteht `user_roles_4.rs`, und die `mod.rs` exportiert den Typ unter dem ursprünglichen Namen `UserRoles`. | AK-24 |
| TF-5 | `RustTypeNameResolverTests` ausführen | Zahlen werden zu `i32`, `i64` oder `f64`, `bool` zu `bool`, `object` zu `serde_json::Value`, `List<T>` zu `Vec<T>`, `Dictionary<K,V>` zu `HashMap<K, V>`, `int?` zu `Option<i32>`. | AK-11, AK-12, AK-13, AK-14 |
| TF-6 | `TypeDependencyResolverTests` ausführen | Abhängigkeiten werden rekursiv gefunden, Nullable und einfache Typen nicht. | AK-9, AK-10, AK-11 |
| TF-7 | Generierte Datei öffnen | Die Datei beginnt mit dem Warnhinweis und den `use`-Anweisungen. | AK-8, AK-26 |
| TF-8 | Generierte Datei mit `cargo check` prüfen | Keine Fehler und keine Warnungen. | AK-8, AK-17 |
| TF-9 | `BuildedSeparatedFiles.Save(clearDestinationFolder: true)` aufrufen | Der Zielordner ist vor dem Schreiben leer. | AK-25 |
| TF-10 | `cargo test` mit einem Import der `lib.rs` ausführen | Alle Typen werden geladen, ohne dass Rust einen unbekannten Typ meldet. | AK-22 |
| TF-11 | `command.to_json()` in Rust ausführen | Das JSON enthält `$type` als erstes Feld mit dem Typnamen für die C#-Deserialisierung, danach die übrigen Eigenschaften. | AK-27, AK-28, AK-29 |
