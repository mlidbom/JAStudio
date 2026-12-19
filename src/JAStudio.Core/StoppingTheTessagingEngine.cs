using System.Threading;
using System.Threading.Tasks;
using Compze.Tessaging.Engine;
using Microsoft.Extensions.Hosting;

namespace JAStudio.Core;

/// <summary>
/// Stops JAStudio's tessaging engine as the generic host stops, before the host disposes the container: the engine then delivers every tevent<br/>
/// left to its observers, and the container, which refuses to be disposed while its engine runs, can be.
/// </summary>
/// <remarks>
/// Shutting down is the application's own job: the container only disposes what it holds.
/// </remarks>
sealed class StoppingTheTessagingEngine(ILocalTessagingEngine engine) : IHostedService
{
   public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

   public Task StopAsync(CancellationToken cancellationToken) => engine.StopAsync(cancellationToken);
}
