---
name: specification-temp-folders-haigent
description: "Done 2026-12-14 06:15 (d23b5e84b): specifications' temp folders under %TEMP%\\JAStudio.Specifications, removed by a normal run; reported on c028a178; no Compze wish (29f71837 closed)"
metadata:
  node_type: memory
  type: project
  originSessionId: 58bc2ae3-4907-4918-9ceb-dba35f527122
  modified: 2026-12-14T05:37:24.541Z
---

**Done 2026-12-14 06:15** by the haigent `specification-temp-folders` (Codex), on Magnus's go on topic
c028a178cbe64dcd804b177b8e53b685: `d23b5e84b` on main, CI green, his JAStudio rebuilt; the haigent archived and its
worktree removed at 06:25.

`SpecificationFolders`, in the new sproj `JAStudio.SpecificationSupport`, hands each specification a folder under
`%TEMP%\JAStudio.Specifications\<pid>-<guid>\`; `src/Directory.Build.targets` gives every test sproj the reference and the
xUnit assembly fixture that deletes the process folder after its last assembly. A killed process leaves its folder. The
add-on's test server gets its folder from its .NET caller. Not tried under NCrunch.

**Left:** Mp3LoudnessNormalization.Specifications now references JAStudio.SpecificationSupport. The `todo:compze:` at
`SpecificationFolders` went in `eeccd0bc8`: Magnus and compze-owner-rep said no wish, it is JAStudio's own job (topic
29f718370fd843beb6f62049c3508594, closed).
