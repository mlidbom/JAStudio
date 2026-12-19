---
name: an-application-owns-its-shutdown
description: "Magnus, 2026-12-19: an application is responsible for its own shutdown, a DI container only for disposing resources; don't wish for Compze to stop things on dispose"
metadata:
  type: feedback
---

Magnus, 2026-12-19, declining a Compze wish that its generic-host integration stop the local tessaging engine: "An
application is responsible for its own shutdown. The DI container is responsible only for disposing resources, not
shutdown."

**Why:** Compze 0.69.0-alpha stopped stopping the tessaging engine when the container is disposed. That was deliberate:
stopping work in flight is the application's decision, not a side effect of disposing.

**How to apply:** JAStudio stops what must stop itself, in its own code, such as `JAStudio.Core.StoppingTheTessagingEngine`,
a hosted service of `CoreAppHost`'s generic host. Don't propose to Compze that disposing or a container integration take
over a shutdown step.
