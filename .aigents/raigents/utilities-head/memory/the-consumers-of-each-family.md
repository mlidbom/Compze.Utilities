---
name: the-consumers-of-each-family
description: "Which fprojs use which Compze.Utilities packages, with their owners' addresses: who to tell of a release, and who must move first at a breaking one (read 2026-12-19)"
metadata:
  type: project
---

What each consumer's package files named on 2026-12-19. Read them again before telling anyone of a release: tell only an
owner whose fproj uses a released package (Magnus, 2026-12-18). The command that read them:
`grep -rohE 'Include="Compze\.(Contracts|Unit|Underscore|SystemBX|Must|xUnit[A-Za-z]*|Threading[A-Za-z.]*)"'
--include=*.props --include=*.csproj` over its main checkout. Not `Directory.Packages.props` alone: DbPool has none.

- **Compze**, compze-owner-rep (aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd): every family, at the versions in its
  `CompzePackagesFromOtherRepositories.props`. Its packages under `src/` stay on the Contracts, Unit and Underscore they
  were released with; the rest take the newest. It releases all its packages at one version.
- **Compze.DbPool**, dbpool-head (aigent:d983379dcf458832ac8821c63aa2b20c): Must, Threading, xUnitBDD and xUnitMatrix,
  versioned in its csproj files, which it has no `Directory.Packages.props` for. It asked to hear before any tag of
  those families, breaking or not, to prepare its move (dbpool-head, 2026-12-19).
- **Compze.Threading**, threading-head (aigent:ffd86bb903f984bbbbd1b6639334b1d2), its own fproj since 2026-12-19: its
  packages use Contracts and Underscore, its specifications Must, xUnitBDD and xUnitMatrix. Must uses Threading back.
- **Cloyt**, cloyt-owner-rep (aigent:f29a85303fb900000000000000000000): Contracts, Unit, Underscore, SystemBX, Must,
  xUnit and xUnitBDD, Threading and Interprocess. Not xUnitMatrix nor Threading.Testing. It also takes Threading through
  Loynks.
- **Deskmancer**, deskmancer-owner-rep (aigent:38af12778b2144849021ab92c652e719): all but Threading.Testing.
  GuestLeases pins Threading, Interprocess, Contracts, Underscore and Unit; MachineLoad and TraceAnalysis use Contracts
  and SystemBX.
- **JAStudio**, jastudio-owner-rep (aigent:a43b85ab188c4fda80d9225247c8f4d7): the same as Cloyt.
- **Loynks**, loynks-owner-rep (aigent:fcc64a3b2648484d9a3d76689910d80c): Threading, Must and xUnitBDD. It caps
  Threading below the next minor, so it hears of each Threading tag before it is pushed.

**Why:** compze-owner-rep handed these over on 2026-12-19, when I took Compze.Utilities over. It once told every owner
of every release, and Magnus asked it to stop bothering those whose fprojs use none of the released packages.

**How to apply:** at each release, read the package files again, and tell each owner what concerns its own code. Add a
consumer here when another fproj starts taking a Utilities package. At a breaking release, Compze, and DbPool when it
uses the family, move first: the role's Releases section.
