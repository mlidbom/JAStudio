using System;
using System.Linq;
using Compze.Internals.SystemCE;

namespace JAStudio.Core.TestUtils;

static class TestEnvDetector
{
   public static bool IsTesting { get; } = AppDomain.CurrentDomain
                                                    .GetAssemblies()
                                                    .Any(a => a.FullName != null && a.FullName.StartsWithOrdinalIgnoreCase("xunit"));
}
