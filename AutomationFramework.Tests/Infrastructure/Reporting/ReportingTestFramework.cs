using System.Reflection;
using Xunit.v3;

namespace AutomationFramework.Tests.Infrastructure.Reporting
{
    public sealed class ReportingTestFramework : XunitTestFramework
    {
        protected override ITestFrameworkExecutor CreateExecutor(
            Assembly assembly)
        {
            return new ReportingTestFrameworkExecutor(assembly);
        }
    }
}