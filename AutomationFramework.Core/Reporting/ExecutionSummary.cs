namespace AutomationFramework.Core.Reporting
{
    public class ExecutionSummary
    {
        public string ExecutionId { get; init; }
            = string.Empty;

        public DateTimeOffset StartTime { get; init; }

        public DateTimeOffset EndTime { get; init; }

        public IReadOnlyList<TestExecutionResult> Results { get; init; }
            = Array.Empty<TestExecutionResult>();

        public int TotalTests =>
            Results.Count;

        public int PassedTests =>
            Results.Count(result =>
                result.Status == TestStatus.Passed);

        public int FailedTests =>
            Results.Count(result =>
                result.Status == TestStatus.Failed);

        public int SkippedTests =>
            Results.Count(result =>
                result.Status == TestStatus.Skipped);

        public int UnknownTests =>
            Results.Count(result =>
                result.Status == TestStatus.Unknown);

        public int ExecutedTests =>
            PassedTests + FailedTests;

        public double SuccessRate =>
            ExecutedTests == 0
                ? 0
                : Math.Round(
                    (double)PassedTests / ExecutedTests * 100,
                    2);

        public TimeSpan TotalDuration =>
            EndTime - StartTime;

        public TimeSpan CumulativeTestDuration =>
            TimeSpan.FromTicks(
                Results.Sum(result => result.Duration.Ticks));

        public TimeSpan AverageTestDuration =>
            ExecutedTests == 0
                ? TimeSpan.Zero
                : TimeSpan.FromTicks(
                    Results
                        .Where(result =>
                            result.Status == TestStatus.Passed ||
                            result.Status == TestStatus.Failed)
                        .Sum(result => result.Duration.Ticks)
                    / ExecutedTests);
    }
}