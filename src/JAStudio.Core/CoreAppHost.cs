using System;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.DependencyInjection.Microsoft;
using Compze.DependencyInjection.Microsoft.Extensions.Hosting;
using Compze.Tessaging.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace JAStudio.Core;

/// <summary>
/// JAStudio's services, with its <see cref="Core.CoreApp"/>, run by a .NET generic host: started by <see cref="AppBootstrapper"/>, for each of<br/>
/// JAStudio's host programs and for the specifications, and stopped by <see cref="Dispose"/>.
/// </summary>
public sealed class CoreAppHost : IDisposable
{
   readonly IHost _host;

   CoreAppHost(IHost host)
   {
      _host = host;
      Root = host.Services.GetRequiredService<IRootResolver>();
      CoreApp = Root.Resolve<CoreApp>();
   }

   /// <summary>Builds the generic host with the container <paramref name="services"/> builds, and starts it.</summary>
   internal static CoreAppHost StartedWith(MicrosoftContainerBuilder services)
   {
      var host = Host.CreateDefaultBuilder()
                     .ConfigureServices(it => it.AddHostedService(provider => new StoppingTheTessagingEngine(provider.GetRequiredService<ILocalTessagingEngine>())))
                     .UseServiceProviderFactory(new MicrosoftServiceProviderFactory(services))
                     .Build();
      //bug: a start that fails leaves the host undisposed, with the container and what its services hold, such as the memory image state
      //   store's lock file in the corpus folder. So a specification whose JAStudio fails to start leaves its folders behind too: the
      //   specifications' CollectionFactory.AppScope could delete them only once the host is disposed. Disposing it here needs care not to hide
      //   the start's exception behind one its disposal throws.
      host.StartAsync().GetAwaiter().GetResult();
      return new CoreAppHost(host);
   }

   /// <summary>JAStudio's services, to resolve what's needed from.</summary>
   public IRootResolver Root { get; }

   public CoreApp CoreApp { get; }

   /// <summary>
   /// Stops JAStudio: first its <see cref="Core.CoreApp"/>, which waits for the background tasks, whose units of work publish their tevents<br/>
   /// through the tessaging engine; then the host, which stops the engine once each tevent left has been observed<br/>
   /// (<see cref="StoppingTheTessagingEngine"/>); then the host's disposal, which disposes the container and its services.
   /// </summary>
   public void Dispose()
   {
      CoreApp.Dispose();
      _host.StopAsync().GetAwaiter().GetResult();
      _host.Dispose();
   }
}
