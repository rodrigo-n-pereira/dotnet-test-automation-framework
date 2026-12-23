namespace AutomationFramework.Core.Reporting
{
    public sealed class TestEvidence
    {
        public string TestId { get; init; } = string.Empty;

        public string Environment { get; init; } = string.Empty;

        public string Browser { get; init; } = string.Empty;

        public string? EvidenceDirectory { get; init; }

        public IReadOnlyList<string> Screenshots { get; init; }
            = Array.Empty<string>();

        public IReadOnlyList<string> Videos { get; init; }
            = Array.Empty<string>();

        public string? LogPath { get; init; }

        public string? TracePath { get; init; }
    }
}