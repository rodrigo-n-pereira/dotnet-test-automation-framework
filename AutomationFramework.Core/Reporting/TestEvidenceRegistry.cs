using System.Collections.Concurrent;

namespace AutomationFramework.Core.Reporting
{
    public sealed class TestEvidenceRegistry
    {
        private readonly ConcurrentDictionary<string, TestEvidence>
            _evidences = new(StringComparer.Ordinal);

        public int Count => _evidences.Count;

        public void Register(TestEvidence evidence)
        {
            ArgumentNullException.ThrowIfNull(evidence);

            ArgumentException.ThrowIfNullOrWhiteSpace(
                evidence.TestId);

            var snapshot = new TestEvidence
            {
                TestId = evidence.TestId,
                Environment = evidence.Environment,
                Browser = evidence.Browser,
                EvidenceDirectory = evidence.EvidenceDirectory,

                Screenshots = Array.AsReadOnly(
                    evidence.Screenshots.ToArray()),

                Videos = Array.AsReadOnly(
                    evidence.Videos.ToArray()),

                LogPath = evidence.LogPath,
                TracePath = evidence.TracePath
            };

            if (!_evidences.TryAdd(snapshot.TestId, snapshot))
            {
                throw new InvalidOperationException(
                    $"Evidence already registered for test: " +
                    $"{snapshot.TestId}");
            }
        }

        public TestEvidence? GetEvidence(string testId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(testId);

            return _evidences.TryGetValue(
                testId,
                out var evidence)
                ? evidence
                : null;
        }

        public TestEvidence? RemoveEvidence(string testId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(testId);

            return _evidences.TryRemove(
                testId,
                out var evidence)
                ? evidence
                : null;
        }

        public void Clear()
        {
            _evidences.Clear();
        }
    }
}