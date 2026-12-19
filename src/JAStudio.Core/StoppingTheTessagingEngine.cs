using System.Threading;
using System.Threading.Tasks;
using Compze.Tessaging.Engine;
using Microsoft.Extensions.Hosting;

namespace JAStudio.Core;

/// <summary>
/// Stops JAStudio's tessaging engine as the generic host stops, before the host disposes the container: the engine then delivers every tevent<br/>
/// left to its observers, and the container, which refuses to be disposed while its engine runs, can be.
/// </summary>
//todo:compze: every application that runs Compze's local tessaging engine in a generic host needs this, since Compze 0.69 no longer stops the
//   engine when the container is disposed. Once Compze.DependencyInjection.Microsoft.Extensions.Hosting stops the engine with the host itself,
//   delete this class and its registration in CoreAppHost.StartedWith.
sealed class StoppingTheTessagingEngine(ILocalTessagingEngine engine) : IHostedService
{
   public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

   public Task StopAsync(CancellationToken cancellationToken) => engine.StopAsync(cancellationToken);
}
