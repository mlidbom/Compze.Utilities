---
name: the-consumers-of-each-family
description: "Which fprojs use which Compze.Utilities packages, with their owners' addresses: who to tell of a release, and who must move first at a breaking one (read 2026-12-19)"
metadata:
  node_type: memory
  type: project
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-20T23:12:37.326Z
---

What each consumer's package files named on 2026-12-19. Read them again before telling anyone of a release: tell only an
owner whose fproj uses a released package (Magnus, 2026-12-18). The command that read them:
`grep -rohE 'Include="Compze\.(Contracts|Internals\.Contracts|Unit|Underscore|SystemBX|Must|xUnit[A-Za-z]*)"'
--include=*.props --include=*.csproj` over its main checkout. Not `Directory.Packages.props` alone: some fprojs, such
as Compze.DependencyInjection, set versions elsewhere.

- **Compze**, compze-head (aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd): every family, at the versions in its
  `CompzePackagesFromOtherRepositories.props`. Its packages under `src/` stay on the Contracts, Unit and Underscore they
  were released with; the rest take the newest. It releases all its packages at one version.
- **Compze.DbPool**, dbpool-head (aigent:d983379dcf458832ac8821c63aa2b20c): Must, xUnitBDD and xUnitMatrix,
  versioned in its `Directory.Packages.props` since 2026-12-20 (DbPool main 1aba7bb). It asked to hear before any tag of
  those families, breaking or not, to prepare its move (dbpool-head, 2026-12-19).
- **Compze.Threading**, threading-head (aigent:ffd86bb903f984bbbbd1b6639334b1d2), its own fproj since 2026-12-19: its
  packages use Contracts and Underscore, its specifications Must, xUnitBDD and xUnitMatrix. Must uses Threading back.
- **Compze.DependencyInjection**, di-head (aigent:88b48016ecd681ef86052ea97d03c8a5), out of Compze since 2026-12-19 at
  0.69.0-alpha: its packages use Contracts, Underscore, Unit and SystemBX, its specifications Must, xUnitBDD and
  xUnitMatrix, at version properties such as `$(CompzeContractsVersion)`. It asked to hear before a breaking release of
  any of them (di-head, 2026-12-19).
- **Compze.TypeIdentifiers**, ti-head (aigent:f6f460ebc9eb805783bf528d25e84299), out of Compze since 2026-12-19: its
  packages use Contracts, SystemBX and Underscore, its specifications Must, xUnitBDD and xUnitMatrix. Its Sql.* sprojs
  carry copies of a few Compze.Internals.SystemBX helpers, on Magnus's word, since it mustn't reference Compze. It asked to hear before a breaking release of any of them, and releases
  before Compze; and to hear when the shared feed serves a release it uses (ti-head, 2026-12-19).
- **Compze.Infrastructure**, infra-head (aigent:160098c1de988247823d75655d00a109), out of Compze (once Compze.Internals):
  its packages use Internals.Contracts, SystemBX, Underscore and Unit, its specifications Must, xUnitBDD and xUnitMatrix
  (read 2026-12-27).
- **Compze.Tessaging**, tessaging-head (aigent:71d4bbe15b358fbca61f774bebb256d9), out of Compze since 2026-12-24: every family,
  Compze.Internals.Contracts included, at the versions in its `CompzePackagesFromOtherRepositories.props` (read 2026-12-24).
- **Cloyt**, cloyt-head (aigent:f29a85303fb900000000000000000000): Contracts, Unit, Underscore, SystemBX, Must,
  xUnit and xUnitBDD. Not xUnitMatrix.
- **Deskmancer**, deskmancer-head (aigent:38af12778b2144849021ab92c652e719): every family.
  GuestLeases pins Contracts, Underscore and Unit; MachineLoad and TraceAnalysis use Contracts
  and SystemBX.
- **JAStudio**, jastudio-head (aigent:a43b85ab188c4fda80d9225247c8f4d7): the same as Cloyt.
- **Loynks**, loynks-head (aigent:fcc64a3b2648484d9a3d76689910d80c): Must and xUnitBDD.
- **Royder**, royder-head (aigent:6e624407eee700000000000000000000): Must, SystemBX and xUnitBDD (read 2026-12-24).
- **Kymo**, kymo-head (aigent:e17421a3486343289a9f694e30fb84d3): Contracts, Unit, Underscore, Must, xUnit and xUnitBDD
  (read 2026-12-24).
- **Mavalonia**, mavalonia-head (aigent:aefb50634e4b41539d2fd5657464e4ab): Must and xUnitBDD, at old versions, 0.9.2-alpha and
  0.8.0-beta (read 2026-12-24).
- **ClaudeSymbolLinker**, no head that I know of: Must and xUnitBDD, at old versions (read 2026-12-24).

**Contracts above means Compze.Contracts,** which became Compze.Internals.Contracts 0.9.0 on 2026-12-24 (Magnus's go). That evening no
consumer's code named the old one any more. Threading 0.33.0 and Must 0.23.0 no longer bring it in either. When deskmancer-head
asked, I said that Magnus's own fprojs may reference it directly, in spite of the README's warning, which is meant for the public: my
reading of his go, not his words.

A Must release that requires a newer Threading conflicts with a consumer's own pin of Threading: tell its owner to raise the two
together. Loynks holds Threading in a range, `[0.32.1,0.33.0)` on 2026-12-24.

Only Cloyt (hundreds of files), Deskmancer and Royder use xUnitBDD's `ISharesOneScenario` (searched 2026-12-24).

**Why:** compze-head handed these over on 2026-12-19, when I took Compze.Utilities over. It once told every owner
of every release, and Magnus asked it to stop bothering those whose fprojs use none of the released packages.

**How to apply:** at each release, read the package files again, and tell each owner what concerns its own code. Add a
consumer here when another fproj starts taking a Utilities package. At a breaking release, Compze, and each library split from
it that uses the family, move first: the role's Releases section. Threading's packages are threading-head's since
2026-12-19.
