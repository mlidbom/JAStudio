---
name: keeping-mains-ci-green
description: "Magnus made me responsible, 2026-12-11, for main's CI never staying red unseen again; after every push to main, wait-for-ci.ps1, and fix a red run at once"
metadata:
  node_type: memory
  type: feedback
  originSessionId: bb1f3435-bc1b-4600-8dc7-ac18841ce509
  modified: 2026-12-11T13:34:55.246Z
---

Magnus, 2026-12-11, on topic 7e9b6645485844aab5bca2c464a6059c, on learning that main's CI had failed on every push for
2½ days unseen: "please consider it your responsibility to ensure that this does not happen from now on."

**How to apply:** after every push to main, mine or a haigent's merge, run `.\dev_scripts\wait-for-ci.ps1` in the
background (it waits for the push's run and says why it failed), and fix a red run at once, whoever's commit broke it.
When I learn of a push by another aigent, check its run too.

**What broke it, 2026-12-09 to 12-11, fixed in c45c0549c, be52c3231 and 306cc61cc:** CI caches the generated JMdict
database by the hash of JAStudio.Dictionary's code. A change there missed the cache, the specification projects generated
it at once in one file and all failed, and a failed run saves no cache. Hidden behind that: CI installs the newest Anki
(26.11 since 2026-12-09), whose SQLite held a subquery's JSON array as a string. Neither shows on Windows, with the
database there and Anki 26.9.

Related: [[a-worktree-for-each-separate-piece-of-work]].

**Known flaky, 2026-12-11:** `When_describing_what_the_heap_holds` failed once on ClrMD's "Unable to get process modules"; a
`bug:` comment at `HeapCensus.OfThisProcessAfterCollectingAllGarbage`. Failed again the same day,
"NoGCRegion mode must be set", with a build beside it (comment in `CollectionsHeldOff`). If it turns CI red, fix it then.
