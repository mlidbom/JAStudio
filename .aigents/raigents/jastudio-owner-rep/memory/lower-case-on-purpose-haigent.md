---
name: lower-case-on-purpose-haigent
description: "Done 2026-12-10 00:50: SystemCE 0.26 and Teventive 0.21 (8d40f8ae5), CA1308 on again with ToLowerInvariantIntentional (f3a5491ad), CA1715 pragmas gone (fb68b74a1); reported on f25532c9"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T23:51:07.522Z
---

**Done 2026-12-10 00:50** by haigent `jastudio-lower-case-on-purpose` (ended, archived with its worktree; machine-manager
told). On `main`: `8d40f8ae5` SystemCE 0.26.0-internal with what the upgrade report moved with it, Compze.Teventive
0.21.0-alpha among them (its tevent-structure analyzers flag nothing); `f3a5491ad` CA1308 back on, 11 calls to
`ToLowerInvariantIntentional()`, 8 comparisons that ignore case, the `StyledText` call removed (HtmlAgilityPack gives
element names in lower case; a new fact with `<B>` guards it). Then mine, `fb68b74a1`: the four tevent files' `#pragma
warning disable CA1715` removed, full-build 0 warnings; no specifications run, as only pragma lines changed. Reported on
tooling-with-magnus's topic f25532c92975410c9389fb83df4923a6.

**Left by the haigent, noticed:** `MenuItem.cs:78` compares chars with `char.ToLowerInvariant` (CA1308 doesn't flag
chars; .NET has nothing clearer); `CardServer` could use ASP.NET's `FileExtensionContentTypeProvider`, which would change
the content type of extensions outside its table.

Related: [[the-warnings-list-a-rule-at-a-time]], [[compze-systemce-0-24-upgrade]].
