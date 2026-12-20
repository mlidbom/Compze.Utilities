---
name: must-and-threading-test-each-other
description: "Compze.Must uses Compze.Threading, and Threading's specifications use Must against Threading's source, so a Threading rename of anything Must's compiled code names breaks both; what keeps it from happening"
metadata:
  node_type: memory
  type: project
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-20T23:12:44.071Z
---

Compze.Must references Compze.Threading as a package, and Compze.Threading's specifications reference Must as a
package while compiling Threading from source. So when Threading renames a type or member that Must's compiled code
names, Threading's own specifications fail with a TypeLoadException. A Must built on the new Threading can't exist
before that Threading is published, and that Threading can't pass its specifications without one. Every consumer
that raises Threading alone fails the same way.

It happened on 2026-12-20 with Threading 0.32.0's renames of `caf()`'s awaitables. `MustActions.ThrowAsync` was the one
place that named one. The fix went out in Must 0.21.0, built on Threading 0.31.0, before Threading 0.32.0:
`ThrowAsync` awaits through `ConfigureAwait(false)`. Magnus approved this exception to the caf standard on
[Compze.Must: one ConfigureAwait(false), so that Compze.Threading 0.32.0 can release?](cloyt:topic?id=ea5d025a4ad74fb78301044f3f882f02)
on 2026-12-21. `AwaitThroughCafPolicy` lists it as an approved call.

What Must's compiled code still names of Threading: `IMonitor`, `IMonitor.New()` and `Locked`, in `MustSerialization`.
threading-head agreed on 2026-12-20 to keep them unchanged through 1.0 unless it tells me first.

**Why:** the cycle is invisible until a Threading release is already prepared, and then it blocks that release.

**How to apply:**
- Before Must names anything more of Threading, weigh whether it should.
- When threading-head announces a breaking Threading release, check what Must's compiled code names against its
  renames.
- The fix is always a Must release built on the old Threading whose compiled code names none of what changes,
  released before the Threading release.

See [[the-consumers-of-each-family]].
