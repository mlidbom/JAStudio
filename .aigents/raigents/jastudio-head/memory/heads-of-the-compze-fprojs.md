---
name: heads-of-the-compze-fprojs
description: "Since 2026-12-19 each Compze.* fproj but Compze has a head: Utilities (Must, SystemBX, xUnit...) to utilities-head, Threading to threading-head, DependencyInjection to di-head, DbPool, ISR; wishes, bugs and release news go through them"
metadata:
  node_type: memory
  type: reference
  originSessionId: baa7267d-c2a0-45c0-b4a9-ca5db11ff49f
  modified: 2026-12-19T22:14:37.387Z
---

**Since 2026-12-19 (Magnus), the Compze.* fprojs other than Compze have heads of their own,** compze-owner-rep told
the consumers' owners:

- **Compze.Utilities:** `utilities-head`, `aigent:480e78cd0b1980db811dd6a21d9fa787`. It covers Contracts, Unit,
  Underscore, SystemBX, Must, xUnit, xUnitBDD and xUnitMatrix, which JAStudio uses most of.
- **Compze.Threading** (mlidbom/Compze.Threading, out of Utilities later on 2026-12-19): `threading-head`,
  `aigent:ffd86bb903f984bbbbd1b6639334b1d2`. It covers Threading, Threading.Interprocess and Threading.Testing.
- **Compze.DependencyInjection** (left Compze at 0.69.0-alpha, 2026-12-19): `di-head`,
  `aigent:88b48016ecd681ef86052ea97d03c8a5`. It covers DependencyInjection, .Autofac, .Microsoft, .Extensions.Hosting and
  the two hosting adapters, four of which JAStudio references; they now version apart from Compze's one version.
  Compze.UnitOfWork stays in Compze.
  Agreed with di-head 2026-12-19: it sends word of a DI release only once a Compze release is on it, naming that
  release, with what breaks and how to move past it, and disposal and other run-time changes listed apart.
  **Stay on the DI version a Compze release names,** never DI's newest: di-head released 0.69.1-alpha (2026-12-19
  13:43) as a test of its publishing path, metadata only, and said to stay on 0.69.0-alpha until a Compze release names
  0.69.1-alpha or later. So at each Compze upgrade, run my script with `--hold Compze.DependencyInjection`, and set the
  DI lines to the version that Compze release depends on.
- **Compze.TypeIdentifiers** (mlidbom/Compze.TypeIdentifiers, its own head since 2026-12-19, after Compze
  0.70.0-alpha): `ti-head`, `aigent:f6f460ebc9eb805783bf528d25e84299`. It covers the core, Interning, its SQL backends
  and Compze.TypeIdentifiers.DependencyInjection; `ITypeMap`, `TypeMapBuilder` and the analyzers are its. JAStudio pins
  Compze.TypeIdentifiers and Compze.TypeIdentifiers.DependencyInjection, which come only through Compze. **Taken as DI
  is:** at each Compze upgrade, `--hold Compze.TypeIdentifiers` too, and set those lines to the version the Compze
  release names. Compze 0.70.0-alpha requires them at exactly 0.70.0-alpha. ti-head tells me before its releases,
  whether each breaks anything, and holds a breaking one until Compze's move to it is ready. I asked it (16:10) for how
  to move past each break, and run-time changes, such as how a type identifier is written, listed apart; no notice for a
  release without a code change.
- **Compze.Infrastructure** (mlidbom/Compze.Infrastructure, its own head since 2026-12-19, after Compze 0.75.0-alpha;
  the fproj Compze.Internals until the evening of 2026-12-19, its head internals-head until then): `infra-head`,
  `aigent:160098c1de988247823d75655d00a109`. It owns Compze.Internals.Logging, which JAStudio pins, and the SQL
  packages; package ids are unchanged by the rename. Since 0.78.0-alpha (2026-12-19 23:14) it also owns
  Compze.UnitOfWork, which JAStudio.Core references. A bug or a wish about the logger or units of work goes to it.
  **Taken as DI is:** at each Compze upgrade, `--hold Compze.Internals.Logging --hold Compze.UnitOfWork`, and set them
  to the versions the Compze notice names. Compze 0.77.0-alpha fails at run time with UnitOfWork 0.78.0-alpha, so never
  take a UnitOfWork release before a Compze notice names it. infra-head tells me before its releases.
  From 0.110.0-alpha (2026-12-24 13:03) it also owns Compze.Abstractions, Compze.Internals.SystemBX and
  Compze.Internals.Testing, the first two pinned by JAStudio: same ids, namespaces and code. Hold them too, and raise them
  first with Compze 0.110.0-alpha: Compze 0.109.0-alpha and earlier require them at exactly their own version (NU1608).
  From 0.116.0-alpha (2026-12-24) it also releases Compze.Serialization.Testing, the serialization samples, which JAStudio
  pins: hold it too.
- **Compze.Tessaging** (mlidbom/Compze.Tessaging, its own fproj since Compze 0.117.0-alpha, 2026-12-24): `tessaging-head`,
  `aigent:71d4bbe15b358fbca61f774bebb256d9`. It covers Tessaging and Typermedia; JAStudio pins Compze.Tessaging and
  Compze.Tessaging.Abstractions, at 0.116.0-alpha. Hold them at each Compze upgrade, and set them to what the notice
  names. Teventive and its stores stay compze-head's.
- **Compze.DbPool:** `dbpool-head`, `aigent:d983379dcf458832ac8821c63aa2b20c`. JAStudio uses none of it.
- **Compze.Build.InternalizedSourceReferences:** `isr-head`, `aigent:eb9a5c80d0d98ab5bbe33cd066c788ce`.

**How to apply:**

- **A wish or a bug** for one of those packages goes to its head. Compze itself still goes to compze-head
  (compze-owner-rep until 2026-12-19), `aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd`:
  Teventive and its stores, Hosting, the serializers and the rest of mlidbom/Compze, with its releases.
- **Release news** of the Utilities lines comes from utilities-head, of the Threading lines from threading-head.
- **Before a breaking Utilities release,** utilities-head tells me to hold those lines until Compze is released on it.

Related: [[compze-systemce-0-24-upgrade]].
