using System.Collections.Concurrent;

namespace AutomationFramework.Core.Reporting
{
    public class TestResultManager
    {
        private readonly ConcurrentDictionary<string, TestExecutionResult>
            _results = new(StringComparer.Ordinal);

        public string ExecutionId { get; }

        public DateTimeOffset StartTime { get; }

        public int Count => _results.Count;

        public TestResultManager(
            string executionId,
            DateTimeOffset startTime)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(executionId);

            ExecutionId = executionId;
            StartTime = startTime;
        }

        public void AddResult(TestExecutionResult result)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentException.ThrowIfNullOrWhiteSpace(result.TestId);

            var snapshot = new TestExecutionResult
            {
                TestId = result.TestId,
                TestName = result.TestName,
                ClassName = result.ClassName,
                Categories = Array.AsReadOnly(
                    result.Categories.ToArray()),
                TestType = result.TestType,
                Status = result.Status,
                Environment = result.Environment,
                Browser = result.Browser,
                StartTime = result.StartTime,
                EndTime = result.EndTime,
                Duration = result.Duration,
                ErrorType = result.ErrorType,
                ErrorMessage = result.ErrorMessage,
                StackTrace = result.StackTrace,
                SkipReason = result.SkipReason,
                EvidenceDirectory = result.EvidenceDirectory,
                Screenshots = Array.AsReadOnly(
                    result.Screenshots.ToArray()),
                Videos = Array.AsReadOnly(
                    result.Videos.ToArray()),
                LogPath = result.LogPath,
                TracePath = result.TracePath
            };

            if (!_results.TryAdd(snapshot.TestId, snapshot))
            {
                throw new InvalidOperationException(
                    $"A result with TestId '{snapshot.TestId}' " +
                    "has already been registered.");
            }
        }

        public IReadOnlyList<TestExecutionResult> GetResults()
        {
            return Array.AsReadOnly(
                _results
                    .ToArray()
                    .Select(item => item.Value)
                    .OrderBy(result => result.StartTime)
                    .ThenBy(result => result.TestName,
                        StringComparer.Ordinal)
                    .ThenBy(result => result.TestId,
                        StringComparer.Ordinal)
                    .ToArray());
        }

        public ExecutionSummary CreateSummary(
            DateTimeOffset endTime)
        {
            if (endTime < StartTime)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(endTime),
                    "End time cannot be earlier than start time.");
            }

            return new ExecutionSummary
            {
                ExecutionId = ExecutionId,
                StartTime = StartTime,
                EndTime = endTime,
                Results = GetResults()
            };
        }
    }
}