namespace AutomationFramework.Core.Reporting
{
    public class TestExecutionResult
    {
        public string TestId { get; init; } = string.Empty;

        public string TestName { get; init; } = string.Empty;

        public string ClassName { get; init; } = string.Empty;

        public IReadOnlyList<string> Categories { get; init; }
            = Array.Empty<string>();

        public string TestType { get; init; } = string.Empty;

        public TestStatus Status { get; init; }
            = TestStatus.Unknown;

        public string Environment { get; init; } = string.Empty;

        public string Browser { get; init; } = string.Empty;

        public DateTimeOffset? StartTime { get; init; }

        public DateTimeOffset? EndTime { get; init; }

        public TimeSpan Duration { get; init; }

        public string? ErrorType { get; init; }

        public string? ErrorMessage { get; init; }

        public string? StackTrace { get; init; }

        public string? SkipReason { get; init; }

        public string? EvidenceDirectory { get; init; }

        public IReadOnlyList<string> Screenshots { get; init; }
            = Array.Empty<string>();

        public IReadOnlyList<string> Videos { get; init; }
            = Array.Empty<string>();

        public string? LogPath { get; init; }

        public string? TracePath { get; init; }
    }
}