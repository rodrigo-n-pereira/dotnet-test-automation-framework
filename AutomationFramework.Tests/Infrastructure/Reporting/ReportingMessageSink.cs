using System.Collections.Concurrent;
using AutomationFramework.Core.Reporting;
using Xunit.Sdk;

namespace AutomationFramework.Tests.Infrastructure.Reporting
{
    public sealed class ReportingMessageSink : IMessageSink
    {
        private readonly IMessageSink _innerSink;

        private readonly ReportingSession _session;

        private readonly ConcurrentDictionary<string, ITestStarting>
            _startedTests = new(StringComparer.Ordinal);

        private readonly ConcurrentDictionary<string, ITestCaseStarting>
            _testCases = new(StringComparer.Ordinal);

        public ReportingMessageSink(
            IMessageSink innerSink,
            ReportingSession session)
        {
            ArgumentNullException.ThrowIfNull(innerSink);
            ArgumentNullException.ThrowIfNull(session);

            _innerSink = innerSink;
            _session = session;
        }

        public bool OnMessage(IMessageSinkMessage message)
        {
            try
            {
                switch (message)
                {
                    case ITestCaseStarting testCaseStarting:

                        _testCases[testCaseStarting.TestCaseUniqueID] =
                            testCaseStarting;

                        break;

                    case ITestStarting testStarting:

                        _startedTests[testStarting.TestUniqueID] =
                            testStarting;

                        break;

                    case ITestPassed testPassed:

                        RegisterResult(
                            testPassed,
                            TestStatus.Passed);

                        break;

                    case ITestFailed testFailed:

                        RegisterResult(
                            testFailed,
                            TestStatus.Failed,
                            errorType: string.Join(
                                Environment.NewLine,
                                testFailed.ExceptionTypes),
                            errorMessage: string.Join(
                                Environment.NewLine,
                                testFailed.Messages),
                            stackTrace: string.Join(
                                Environment.NewLine,
                                testFailed.StackTraces));

                        break;

                    case ITestSkipped testSkipped:

                        RegisterResult(
                            testSkipped,
                            TestStatus.Skipped,
                            skipReason: testSkipped.Reason);

                        break;

                    case ITestNotRun testNotRun:

                        RegisterResult(
                            testNotRun,
                            TestStatus.Unknown);

                        break;

                    case ITestFinished testFinished:

                        _startedTests.TryRemove(
                            testFinished.TestUniqueID,
                            out _);

                        break;

                    case ITestCaseFinished testCaseFinished:

                        _testCases.TryRemove(
                            testCaseFinished.TestCaseUniqueID,
                            out _);

                        break;
                }
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(
                    $"Failed to process reporting message: " +
                    $"{exception}");
            }

            return _innerSink.OnMessage(message);
        }

        private void RegisterResult(
            ITestResultMessage message,
            TestStatus status,
            string? errorType = null,
            string? errorMessage = null,
            string? stackTrace = null,
            string? skipReason = null)
        {
            var testId = message.TestUniqueID;

            _startedTests.TryGetValue(
                testId,
                out var testStarting);

            _testCases.TryGetValue(
                message.TestCaseUniqueID,
                out var testCase);

            var evidence = _session.EvidenceRegistry
                .GetEvidence(testId);

            var categories = testStarting?.Traits
                .Where(trait => string.Equals(
                    trait.Key,
                    "Category",
                    StringComparison.OrdinalIgnoreCase))
                .SelectMany(trait => trait.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray()
                ?? Array.Empty<string>();

            var className =
                testCase?.TestClassName ?? string.Empty;

            var testName =
                testStarting?.TestDisplayName
                ?? testCase?.TestCaseDisplayName
                ?? testId;

            var result = new TestExecutionResult
            {
                TestId = testId,

                TestName = testName,

                ClassName = className,

                Categories = categories,

                TestType = ResolveTestType(
                    className,
                    categories),

                Status = status,

                Environment =
                    evidence?.Environment ?? string.Empty,

                Browser =
                    evidence?.Browser ?? string.Empty,

                StartTime = testStarting?.StartTime,

                EndTime = message.FinishTime,

                Duration = TimeSpan.FromSeconds(
                    (double)message.ExecutionTime),

                ErrorType = errorType,

                ErrorMessage = errorMessage,

                StackTrace = stackTrace,

                SkipReason = skipReason,

                EvidenceDirectory =
                    evidence?.EvidenceDirectory,

                Screenshots =
                    evidence?.Screenshots
                    ?? Array.Empty<string>(),

                Videos =
                    evidence?.Videos
                    ?? Array.Empty<string>(),

                LogPath = evidence?.LogPath,

                TracePath = evidence?.TracePath
            };

            _session.ResultManager.AddResult(result);
        }

        private static string ResolveTestType(
            string className,
            IReadOnlyList<string> categories)
        {
            if (categories.Contains(
                "Unit",
                StringComparer.OrdinalIgnoreCase))
            {
                return "Unit";
            }

            if (className.Contains(
                ".Web.",
                StringComparison.OrdinalIgnoreCase))
            {
                return "Web";
            }

            if (className.Contains(
                ".Api.",
                StringComparison.OrdinalIgnoreCase))
            {
                return "API";
            }

            if (className.Contains(
                ".Mobile.",
                StringComparison.OrdinalIgnoreCase))
            {
                return "Mobile";
            }

            if (categories.Contains(
                "Integration",
                StringComparer.OrdinalIgnoreCase))
            {
                return "Integration";
            }

            return "Other";
        }
    }
}