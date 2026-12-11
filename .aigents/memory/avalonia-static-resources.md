---
name: avalonia-static-resources
description: "A StaticResource with no definition in reach builds clean; on a non-control (DataGridColumn, Setter) it crashes Anki when the window opens, on a control it silently does nothing. Shared ones like JapaneseFont live in App.axaml"
metadata:
  type: project
---

A `{StaticResource X}` with no definition in reach compiles clean. What happens when the window loads depends on the
target (Avalonia 12's `StaticResourceExtension.ProvideValue`, read on 2026-11-08):
- **not a `Control`** (a `DataGridTextColumn`, a `Setter`, …): throws `KeyNotFoundException`, which takes Anki down. It
  happened on 2026-11-08 with `<DataGridTextColumn FontFamily="{StaticResource JapaneseFont}">` in ImportProfilesWindow,
  when each view defined `JapaneseFont` itself;
- **a `Control`** (a `TextBox`, a `TextBlock` in a cell template): no exception. It becomes a delayed lookup, and when nothing
  defines the key the property silently stays unset.

Since 2026-11-08 `JapaneseFont` is defined once, in `App.axaml`'s `Application.Resources`. Verified the same day with a
window spec: a `DataGridTextColumn` using it resolves at load, with no definition in the view.

**How to apply:** put resources shared by several views in `App.axaml`, not per view. Before using a StaticResource, grep
for its `x:Key`. A `JAStudio.UI.Views.Specifications` spec that opens the window catches the crashing kind (verified by
reproducing the crash), not the silent one; look at the rendered image for that.
