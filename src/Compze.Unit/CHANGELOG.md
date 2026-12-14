# Changelog

All notable changes to Compze.Unit will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.8.0

- **Breaking: `Unit`, `UnitStatics`, `UnitConvert` and `UnitInvokeExtensions` are in the root namespace `Compze` (was
  `Compze.SystemCE`),** as `Unit` is no convenience over the BCL but a type of its own. Replace `using Compze.SystemCE;` with
  `using Compze;`, which code in a namespace under `Compze` doesn't need, and `using static Compze.SystemCE.UnitStatics;` with
  `using static Compze.UnitStatics;`. Code compiled against 0.7.0 must be rebuilt, as the types' full names changed.

## 0.7.0

- The Compze.Unit API is settled. This release drops the pre-release marker. Until 1.0, a minor version may still introduce a breaking API change.

## 0.6.1-beta

- **Released from its own repository now, [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities),** where it moved from Compze's with its history. Nothing else changes for you.

## 0.6.0-beta

- Internal refactoring; updated for the restructured Compze package layout.

## 0.5.0-beta

- Initial release
