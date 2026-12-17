---
name: php
description: >-
  Regeln für PHP-Arbeit: Composer-Projekt einrichten, PSR-12 und PSR-4,
  strikte Typen (declare(strict_types=1)), PHPStan/Psalm, PHPUnit, Enums,
  readonly Properties, Named Arguments, Typdeklarationen und Composer-Pakete
  veröffentlichen. Anwenden bei PHP, Composer, PSR-12, PSR-4, PHPStan, Psalm,
  PHPUnit, strict_types, Enum, readonly, Typdeklaration, composer.json,
  composer require, composer install, PHP-Fehler und PHP-Update.
---

# PHP

Diese Skill fasst die Regeln für die tägliche PHP-Arbeit zusammen.

## Wann aktivieren

- Der Nutzer sagt „PHP", „Composer", „PSR-12", „PSR-4", „PHPStan", „Psalm", „PHPUnit", „strict_types", „Enum", „readonly", „composer.json", „PHP-Update".
- Eine `composer.json`, `phpstan.neon`, `phpunit.xml` oder eine `.php`-Datei wird angelegt oder geändert.
- Ein Build, Typecheck, Test oder Lint mit PHP läuft oder schlägt fehl.

## Grundregeln

- **PHP-Version zuerst prüfen:** `php --version` und die Anforderung in `composer.json` (`require.php`). Ziel ist PHP 8.3 oder neuer, sofern das Projekt nichts anderes verlangt.
- **Erst Baseline, dann ändern.** Vor jeder Änderung `composer validate`, `composer install`, PHPStan/Psalm, PHPUnit und Lint laufen lassen und das Ergebnis festhalten.
- **Composer aus dem Repo ableiten** (`composer.lock`, `composer.json`, CI), nicht aus Gewohnheit. Kein `composer update` ohne Grund; `composer install` nutzt das Lockfile.
- **Keine Abkürzungen, die Prüfungen schwächen:** kein `@phpstan-ignore` ohne Begründung, kein `mixed` als Standardtyp, kein Absenken des PHPStan-Levels, kein `error_reporting(0)`, kein `@`-Operator zum Unterdrücken von Fehlern.
- **Laufzeitverhalten nicht ändern**, nur um Typen zu befriedigen. Echte Bugs klein und korrekt beheben, benennen und testen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Projekt einrichten

- `composer init` oder `composer.json` von Hand anlegen; `name` im Format `vendor/package`, `type` auf `library` für Bibliotheken.
- `require.php` auf die Zielversion setzen, zum Beispiel `"php": ">=8.3"`.
- PSR-4-Autoload in `composer.json`:

```json
{
  "autoload": {
    "psr-4": {
      "Vendor\\Package\\": "src/"
    }
  },
  "autoload-dev": {
    "psr-4": {
      "Vendor\\Package\\Tests\\": "tests/"
    }
  }
}
```

- Nach Änderung an `autoload` oder `autoload-dev`: `composer dump-autoload`.
- Abhängigkeiten mit `composer require` und `composer require --dev` ergänzen, nicht von Hand in `composer.json` schreiben.
- `composer.lock` versionieren; bei Bibliotheken ist das Lockfile für die Entwicklung, nicht für Konsumenten.

## Strikte Typen

- **Jede PHP-Datei beginnt mit `declare(strict_types=1);`** direkt nach `<?php` und vor `namespace`.
- Parameter, Rückgabewerte und Eigenschaften immer typisieren. Kein `mixed`, wenn ein konkreter Typ möglich ist.
- `void` für Methoden ohne Rückgabe, `never` für Methoden, die immer werfen oder beenden.
- Nullable Typen mit `?T` oder `T|null`; Union-Typen nur, wenn wirklich mehrere Typen erlaubt sind.
- Generische Typen über PHPDoc (`@template`, `@param`, `@return`) dokumentieren, wenn PHPStan/Psalm sie prüfen soll.
- `readonly` für Eigenschaften, die nach der Konstruktion nicht mehr geändert werden; `readonly class` für Wertobjekte.
- Enums (PHP 8.1+) statt Konstanten, wenn eine feste Wertemenge gemeint ist; `enum Status: string` für String-Enums.

## Fehler durch Modellierung beheben

Bevorzugt in dieser Reihenfolge:

1. Präzise Typen: Union-Typen, Enums, `readonly`, `never`, `array`-Formen über PHPDoc.
2. An Grenzen eingrenzen: `is_string`, `is_int`, `instanceof`, `match`, `filter_var` für Eingaben von außen.
3. Nullable mit echten Prüfungen, Nullsafe-Operator `?->`, Null-Coalescing `??` behandeln.
4. Generische Beziehungen über PHPDoc erhalten, nicht zu `array` oder `mixed` kollabieren.
5. `assert()` nur für Invarianten, die im Testlauf geprüft werden; nicht als Ersatz für echte Prüfungen.

## Qualitätssicherung

- **PHPStan** (bevorzugt) oder **Psalm** mit mindestens Level 6, für neue Projekte Level 8 oder `max`. Konfiguration in `phpstan.neon` mit `paths: [src, tests]`.
- **PHPUnit** für Tests; `phpunit.xml` mit `bootstrap="vendor/autoload.php"` und Testsuiten für `tests/`.
- **PHP-CS-Fixer** oder **PHP_CodeSniffer** mit PSR-12-Regelsatz für Formatierung.
- Alle drei Werkzeuge als Dev-Abhängigkeiten und als Composer-Skripte:

```json
{
  "scripts": {
    "test": "phpunit",
    "stan": "phpstan analyse",
    "cs": "php-cs-fixer fix --dry-run --diff"
  }
}
```

- Vor dem Abschluss `composer validate --strict`, `composer test`, `composer stan` und `composer cs` laufen lassen.

## Pakete veröffentlichen

- `composer.json` braucht `name`, `description`, `license`, `type`, `require` und `autoload`.
- `version` nicht in `composer.json` eintragen; Composer leitet die Version aus Git-Tags ab.
- `composer validate --strict` muss fehlerfrei sein.
- `.gitattributes` mit `export-ignore` für Tests, CI und Konfiguration, damit das Archiv schlank bleibt.
- `composer archive` erzeugt ein ZIP für die Prüfung; Inhalt kontrollieren.
- Kein `vendor/` und keine Zugangsdaten im Repository; `.gitignore` mit `/vendor/` und `.env`.

## Pitfalls

- `declare(strict_types=1);` fehlt oder steht nach `namespace` → Typen werden schwach geprüft.
- `composer update` statt `composer install` → Lockfile wird ungewollt geändert.
- `autoload` geändert, aber `composer dump-autoload` vergessen → Klassen werden nicht gefunden.
- `mixed` oder `array` ohne PHPDoc → PHPStan kann nichts prüfen.
- `@`-Operator oder `error_reporting(0)` → Fehler verschwinden still.
- `version` in `composer.json` → Kollision mit Git-Tags.
- `vendor/` im Repository → aufgeblähtes Repository, Konflikte.
- `readonly` auf einer Eigenschaft, die später gesetzt wird → Fehler zur Laufzeit.
- Enum-Fall mit `->value` verwechselt → `value` nur bei Backed Enums.

## Prüfliste

- [ ] `php --version` und `require.php` geprüft
- [ ] Baseline (Composer, PHPStan/Psalm, PHPUnit, Lint) vor der Änderung festgehalten
- [ ] `declare(strict_types=1);` in jeder geänderten Datei
- [ ] Alle Parameter, Rückgabewerte und Eigenschaften typisiert
- [ ] Keine Prüfungen geschwächt (`mixed`, `@phpstan-ignore`, `@`, `error_reporting(0)`)
- [ ] Laufzeitverhalten unverändert; echte Bugs benannt und getestet
- [ ] `composer validate --strict`, Tests, PHPStan und Lint grün
- [ ] Bei Veröffentlichung: `composer archive` geprüft, `vendor/` nicht im Repository
- [ ] Ergebnisdateien und Laufzeitverhalten geprüft, nicht nur Agentenbericht
