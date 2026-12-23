namespace AutomationFramework.Core.Reporting
{
    public sealed class ReportingSession
    {
        public string ExecutionId { get; }

        public string ExecutionDirectory { get; }

        public DateTimeOffset StartTime { get; }

        public TestEvidenceRegistry EvidenceRegistry { get; }

        public TestResultManager ResultManager { get; }

        public ReportingSession(
            string executionId,
            string executionDirectory,
            DateTimeOffset startTime)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(
                executionId);

            ArgumentException.ThrowIfNullOrWhiteSpace(
                executionDirectory);

            ExecutionId = executionId;

            ExecutionDirectory = Path.GetFullPath(
                executionDirectory);

            StartTime = startTime;

            EvidenceRegistry = new TestEvidenceRegistry();

            ResultManager = new TestResultManager(
                executionId,
                startTime);
        }

        public ExecutionSummary CreateSummary(
            DateTimeOffset endTime)
        {
            return ResultManager.CreateSummary(endTime);
        }
    }
}