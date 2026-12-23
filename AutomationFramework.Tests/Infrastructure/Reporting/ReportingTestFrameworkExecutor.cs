using System.Reflection;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Reporting;
using Xunit.Sdk;
using Xunit.v3;

namespace AutomationFramework.Tests.Infrastructure.Reporting
{
    public sealed class ReportingTestFrameworkExecutor
        : XunitTestFrameworkExecutor
    {
        public ReportingTestFrameworkExecutor(Assembly assembly)
     : base(new XunitTestAssembly(
         assembly,
         configFilePath: null))
        {
        }

        public override async ValueTask RunTestCases(
            IReadOnlyCollection<IXunitTestCase> testCases,
            IMessageSink executionMessageSink,
            ITestFrameworkExecutionOptions executionOptions,
            CancellationToken cancellationToken)
        {
            var startTime = DateTimeOffset.UtcNow;

            var executionId =
                $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{Guid.NewGuid():N}";

            var executionDirectory =
                GetExecutionDirectory(executionId);

            var session = ReportingSessionManager.Shared
                .StartSession(
                    executionId,
                    executionDirectory,
                    startTime);

            try
            {
                var reportingMessageSink =
                    new ReportingMessageSink(
                        executionMessageSink,
                        session);

                await base.RunTestCases(
                    testCases,
                    reportingMessageSink,
                    executionOptions,
                    cancellationToken);
            }
            finally
            {
                try
                {
                    var summary = session.CreateSummary(
                        DateTimeOffset.UtcNow);

                    var reportGenerator =
                        new HtmlReportGenerator();

                    await reportGenerator.GenerateAsync(
                        summary,
                        session.ExecutionDirectory);
                }
                catch (Exception exception)
                {
                    Console.Error.WriteLine(
                        $"Failed to generate HTML report: " +
                        $"{exception}");
                }
                finally
                {
                    ReportingSessionManager.Shared
                        .EndSession(session);
                }
            }
        }

        private static string GetExecutionDirectory(
            string executionId)
        {
            var settings = ConfigurationManager.Settings;

            var directory = new DirectoryInfo(
                AppContext.BaseDirectory);

            while (directory is not null)
            {
                if (directory.GetFiles("*.sln").Length > 0 ||
                    directory.GetFiles("*.slnx").Length > 0)
                {
                    return Path.GetFullPath(
                        Path.Combine(
                            directory.FullName,
                            settings.ArtifactsPath,
                            executionId));
                }

                directory = directory.Parent;
            }

            return Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    settings.ArtifactsPath,
                    executionId));
        }
    }
}