---
name: threading-declined-a-count-of-changes
description: "The worked example of Threading's pit-of-success standard: Magnus declined an awaitable count of changes (2026-12-10), as easy for consumers to write over IAwaitableThreadShared"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 87767e65-9cfa-43b6-ba81-f4a52de6e087
  modified: 2026-12-19T07:04:35.645Z
---

Compze.Threading takes only synchronization abstractions that are hard to get right, not small utilities consumers can
write correctly over its own types. Magnus declined `ICountOfChanges`, an awaitable count of changes that the tooling
wished for, on 2026-12-10: "If this is just about a small utility class that has little to do with threading I'm not
sure compze should be getting involved. Is this the type of hard to get right threading abstraction that people need
Compze.Threading to help them avoid pitfalls of?" See
[Compze wish: an awaitable count of changes in Compze.Threading](cloyt:topic?id=29368cf54751450c92a0f27619e6f1b4).

**Why:** the hard part, the lock, the wake-ups and waiting without a thread, was already `IAwaitableThreadShared`. What
the wish added was three lines anyone writes correctly, and its one pitfall, noting the count before reading, was a
habit of use that no type can enforce. The proposal to build a count into `IAwaitableCriticalSection` was withdrawn as
speculative API: no consumer followed state that way.

**How to apply:** for each Threading wish, ask what is hard about it that Threading's existing types don't already
handle. If the answer is "nothing", recommend no, and let the consumer keep its few lines. The role's three questions
on the Threading standard are the same test.
