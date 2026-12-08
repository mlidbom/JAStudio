using System;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.DependencyInjection.Microsoft;
using Compze.DependencyInjection.Microsoft.Extensions.Hosting;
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
                     .UseServiceProviderFactory(new MicrosoftServiceProviderFactory(services))
                     .Build();
      host.StartAsync().GetAwaiter().GetResult();
      return new CoreAppHost(host);
   }

   /// <summary>JAStudio's services, to resolve what's needed from.</summary>
   public IRootResolver Root { get; }

   public CoreApp CoreApp { get; }

   /// <summary>
   /// Stops JAStudio: first its <see cref="Core.CoreApp"/>, which waits for the background tasks, whose units of work publish their tevents<br/>
   /// through the tessaging engine; then the host, whose disposal disposes the container, which stops the engine first, once each tevent left<br/>
   /// has been observed, and then disposes the services.
   /// </summary>
   public void Dispose()
   {
      CoreApp.Dispose();
      _host.StopAsync().GetAwaiter().GetResult();
      _host.Dispose();
   }
}
