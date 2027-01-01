# Changelog

All notable changes to Compze.xUnit will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.19.2-beta

- **Internal only:** names that were clauses are nouns and verbs, as most .NET code names such things. Nothing changed for a
  consumer.

## 0.19.1-beta

- Compze.xUnit is unchanged. Released with Compze.xUnitBDD and Compze.xUnitMatrix 0.19.1-beta.

## 0.19.0-beta

- Compze.xUnit is unchanged. Released with Compze.xUnitBDD and Compze.xUnitMatrix 0.19.0-beta.

## 0.18.1-beta

- Compze.xUnit is unchanged. Released with Compze.xUnitBDD and Compze.xUnitMatrix 0.18.1-beta.

## 0.18.0-beta

- Compze.xUnit is unchanged. Released with Compze.xUnitBDD and Compze.xUnitMatrix 0.18.0-beta.

## 0.17.0-beta

- Released with Compze.xUnitBDD and Compze.xUnitMatrix 0.17.0-beta. The Compze.xUnit API is unchanged.

## 0.16.0-beta

- Released with Compze.xUnitBDD 0.16.0-beta. The Compze.xUnit API is unchanged.

## 0.15.0-beta

- **Internal only:** it holds the combination a test case runs under, which Compze.xUnitMatrix sets and Compze.xUnitBDD reads, so that Compze.xUnitBDD's `ISharesOneScenario` keeps a scenario apart for each. Nothing changed for a consumer.

## 0.14.0-beta

- **Internal only:** it holds what Compze.xUnitBDD and Compze.xUnitMatrix share for a test that runs only in the class that declares it, and fails if that class is abstract. Nothing changed for a consumer.

## 0.13.0-beta

- **Released from its own repository now, [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities),** where it moved from Compze's with its history.
- **Released together with Compze.xUnit, Compze.xUnitBDD and Compze.xUnitMatrix, at one version,** whatever changed: the version jumps to the family's. A beta now, as the rest of its family.

## 0.3.0-alpha

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.

## 0.2.0-alpha

### Changed
- Requires xUnit.net v3 4.0 or later (below 5.0). xUnit.net 4.0 changed the extensibility API in ways that are not
  binary compatible with 3.x, so this version does not work with xUnit.net 3.x; stay on 0.1.1-alpha for that.

## 0.1.1-alpha

- The visibility sweep reaches this package: non-public machinery moves below `_internal`/`_private` namespace sections — the markers that replaced the old `Internal`/`Private` spelling — and types and members are narrowed to the least visibility that compiles.

## 0.1.0-alpha

- Initial pre-release
