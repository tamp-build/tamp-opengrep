# Changelog

All notable changes recorded here. [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format; [SemVer](https://semver.org/spec/v2.0.0.html) versions.

## [Unreleased]

## [1.12.1] - 2026-12-28 - a severity threshold no longer drops the more severe findings

### Fixed

- **`SeverityThreshold` reported only the one level it named, not that level and above** ([#19](https://github.com/tamp-build/tamp-opengrep/issues/19)). It emitted a single `--severity`, which opengrep treats as an exact match. **Every scan run with a threshold of `Warning` or `Info` on an earlier version is missing findings**: `Warning` skipped every `ERROR` rule, and `Info` ran `INFO` rules only. The scan still exited 0 and wrote a valid SARIF file, so nothing showed that rules had been skipped.

  `Warning` now emits `--severity=WARNING --severity=ERROR`. `Info`, the lowest level, now emits no flag, because opengrep runs every rule without one. `Error` emits what it did before.

  **After upgrading**, run the affected scans again and do not rely on their earlier results. Expect more findings, and a gate on the finding count may start to fail: those findings were there before and were not reported.

### Known limitation

- A threshold of `Warning` or `Error` still skips every rule that declares `LOW`, `MEDIUM`, `HIGH` or `CRITICAL`, as it did before. opengrep rules may use those names, but `--severity` accepts only `INFO`, `WARNING` and `ERROR` (checked on 1.22.0, 1.33.1 and 2.2.0). If your rule packs use them, set no threshold and filter the SARIF output. The README and the XML docs now say this.

## [1.12.0] - 2026-11-20 - .NET 11 in, .NET 8 and .NET 9 out

### Changed

- **Multi-targets `net10.0;net11.0`** instead of `net8.0;net9.0;net10.0` ([ADR 0015](https://github.com/tamp-build/tamp/blob/main/docs/adr/0015-target-framework-strategy.md)). .NET 11 shipped 2026-11-10 and .NET 8 and .NET 9 reached end of support the same day; the rule is to add a TFM the day a release ships and drop one the day Microsoft ends its support. `global.json` pins SDK 11.0.100.

  **If you target `net8.0` or `net9.0`, stay on the previous version** — this one carries no assets your project can resolve.

- **`Tamp.*` pinned to 1.21.0**, which carries a SARIF fix worth knowing about if this package's output is read as evidence: before 1.21.0, a SARIF result whose scanner omitted `level` was read as `none` — the least severe value — instead of the declared `warning`, on every runtime before net11 ([tamp#166](https://github.com/tamp-build/tamp/issues/166)).

- **Publishing moved to nuget.org trusted publishing (OIDC).** The `tamp_nuget_api_key` org secret expired 2026-11-01 along with every other pre-2026-08-17 nuget.org key. The publish job now mints a short-lived key from its own OIDC token, so there is no long-lived credential to rotate or leak.

## [1.11.3] — 2026-09-27

### Added

- Package now ships XML documentation files (`.xml`) alongside the assembly, so consumers get IntelliSense and API docs. (Mirrors [tamp-build/tamp#3](https://github.com/tamp-build/tamp/pull/50).)

### Changed

- **TAM-254 — Repository migration.** Moved from the main `tamp` monorepo into this satellite repo. Package ID, namespace, public API, and version line unchanged — adopters see no break.

## [1.11.1] and earlier

Shipped from the main `tamp` monorepo. See [`tamp-build/tamp` CHANGELOG](https://github.com/tamp-build/tamp/blob/main/CHANGELOG.md) for the pre-migration history.
