; The rules of Compze.CodePolicies.Analyzers that a release has shipped, by release: Roslyn's release tracking
; (https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md).
; At each release, AnalyzerReleases.Unshipped.md's rules move here, under a heading of the release's version without its
; prerelease label, which Roslyn's release tracking doesn't read.

## Release 0.1.0

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
CompzeCodePolicies0001 | NamespaceVisibility | Warning | TypePlacementAnalyzer: a public type is in an _internal or _private namespace
CompzeCodePolicies0002 | NamespaceVisibility | Warning | TypePlacementAnalyzer: an internal type is outside _internal and _private namespaces
CompzeCodePolicies0003 | NamespaceVisibility | Warning | PrivateTypeUsageAnalyzer: a type in another assembly's _private namespace is used
CompzeCodePolicies0004 | NamespaceVisibility | Warning | InternalsVisibleToAnalyzer: test code whose name doesn't say that it tests internals is granted them
