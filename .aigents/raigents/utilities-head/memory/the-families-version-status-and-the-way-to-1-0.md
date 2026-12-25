---
name: the-families-version-status-and-the-way-to-1-0
description: "Which families are unmarked, which stay alpha and why, and what stands before 1.0 for Must: Magnus's decisions of 2026-12-05 to 2026-12-19"
metadata:
  node_type: memory
  type: project
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-19T07:04:25.330Z
---

Magnus's standing decisions on the families' versions, handed over by compze-head on 2026-12-19:

- **Threading and Must go 1.0 stable after they move out of Compze.Utilities:** Threading to an fproj of its own first,
  Must next, and Must keeps its Threading dependency (Magnus, 2026-12-19, on
  [Threading moves out of utilities](cloyt:topic?id=be020f14dd0845a8ba1dab6e058cd8cc): "both Threading and Must will go
  1.0 stable after the extraction"). Each 1.0 is separate work after the move ([[a-move-is-only-a-move]]); the older
  points below are what it weighs.
- **Each family has its own version and cadence,** with no lockstep with Compze, whose packages require Utilities by
  minimum version (2026-12-05, [Split out more fprojs](cloyt:topic?id=5fcc183f7e254f758985e508e6e7a36a); reaffirmed
  2026-12-12 and 2026-12-18 on
  [Compze's release checks: what they caught and what they cost](cloyt:topic?id=b31487ed146f4a018724239fe21d2bc7)).
- **Compze.Threading is threading-head's since 2026-12-19,** with its version status, `caf()` and its 1.0: handed over
  in full. Must depends on it as a package, unmarked since 0.28.0.
- **Must, Underscore and Unit are unmarked** since Must 0.19.0 and Underscore and Unit 0.7.0, and Must keeps its
  Threading dependency (2026-12-11, [Must's version status](cloyt:topic?id=5b6ef683ac3a4c6dbdbb03676b4b5eba)). Before
  Must's 1.0, settle its open snames: `ContainExactlyInAnyOrder`, the `//Todo: rename` in `EnumerableAssertions`, and
  `Must(predicate)`.
- **Contracts is unmarked, as Compze.Internals.Contracts since 0.9.0** (2026-12-24): Must is, and depends on it. Whether it goes 1.0
  is Magnus's open question on [Contracts goes stable?](cloyt:topic?id=d3da234f5b844afba0d8cfc4dd692ac5).
- **SystemBX holds only what is stable, designed for every consumer, and better than the BCL;**
  Compze.Internals.SystemBX, in Compze.Infrastructure since 2026-12-24, is Compze's catch-all (2026-12-10,
  [Split SystemCE: a stable Compze.SystemCE in Compze.Utilities](cloyt:topic?id=088d0298ff9c4bf8853aa10467c27cac); the
  rename to BX came 2026-12-14).

**Why:** an unmarked package can't depend on a marked one (NuGet's NU5104), and a version can't step back: NuGet orders
0.9.0 below 0.10.0-alpha, so Must's first unmarked version had to be 0.19.0.

**How to apply:** before dropping a marker or going 1.0, check the family's dependencies are unmarked, and put the step
to Magnus.
