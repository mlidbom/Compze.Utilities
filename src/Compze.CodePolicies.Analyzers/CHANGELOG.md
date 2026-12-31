# Changelog

All notable changes to Compze.CodePolicies.Analyzers will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.1.1-beta

- **Programs without a csproj, run with `dotnet run --file`, are no longer checked.** They get the package through
  `Directory.Build.props`, and those that declare types didn't compile where the checks are errors. Programs with a csproj are
  checked as before.

## 0.1.0-beta

- **Initial release:** four checks that keep the namespaces of a csproj honest about what is public.
  - `CompzeCodePolicies0001`: a public type is in an `_internal` or `_private` namespace.
  - `CompzeCodePolicies0002`: an internal type is outside `_internal` and `_private` namespaces.
  - `CompzeCodePolicies0003`: a type in a `_private` namespace of another assembly is used.
  - `CompzeCodePolicies0004`: test code whose name doesn't say that it tests internals is granted them.
