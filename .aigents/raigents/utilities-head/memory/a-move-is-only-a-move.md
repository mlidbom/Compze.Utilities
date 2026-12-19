---
name: a-move-is-only-a-move
description: "Magnus, 2026-12-19: moving a package to another fproj changes nothing else: no version, no API, no 1.0, no follow-up work in the same step"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-19T07:31:38.927Z
---

Moving a family out of Compze.Utilities, as Threading now and Must next, is only a move. Its versions, its API and its
behavior stay as they are, and the first release from its new repository is its next real one, at the version it would
have had anyway. Going 1.0, settling names, or any other change is separate work, before or after.

**Why:** Magnus, 2026-12-19, on [Threading moves out of utilities](cloyt:topic?id=be020f14dd0845a8ba1dab6e058cd8cc),
turning down Threading 1.0.0 as the new repository's first release: "No changing that kind of stuff as part of the
move. Recipe for disaster." And of Must's 1.0 and its open names: "Separate work. You do NOT worry about that here."

**How to apply:** a brief for a move says so, and scopes out every change beyond the move. When Must moves out, its 1.0
is a pow of its own. See [[the-families-version-status-and-the-way-to-1-0]].
