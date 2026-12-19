---
name: alpha-breaks-are-fixed-when-they-happen
description: "Magnus, 2026-12-12: no machinery to make a rare break between released packages impossible; when a release breaks a consumer, release the fix then"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-19T07:04:30.541Z
---

When a Utilities release breaks a published package that uses it, we release the fix then. We don't build checks that
make such a break impossible. Magnus, 2026-12-12, deleting the post-release binding check with nothing in its place:
"We are alpha. Things break. When they break we fix them. We iterate fast."

**Why:** the check, which bound every published Compze package against each Utilities release, cost far more to build
and keep working than the breaks it prevented, about one a month (it caught three in its month). Magnus: "to guarantee
that that absolutely never can happen we are spending orders of magnitude more time than the fixes took". See
[Utilities' release runs Compze's binding check from a Compze checkout](cloyt:topic?id=1f3fb3f1888040e7ba34cde0d9b13675).

**How to apply:**
- Before proposing any check or gate, count the failures it would have prevented, and what their fixes cost.
- The one coordination kept is cheap: a breaking release is tagged only once Compze, and DbPool when it uses the family,
  have prepared their moves onto it, and they release right after it (the role's Releases section).
- Related: [[the-consumers-of-each-family]], [[the-families-version-status-and-the-way-to-1-0]].
