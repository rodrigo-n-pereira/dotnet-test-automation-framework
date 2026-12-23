using AutomationFramework.Core.Reporting;

namespace AutomationFramework.Tests.Unit.Reporting
{
    public class ReportingSessionManagerTests
    {
        private readonly ReportingSessionManager _manager = new();

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateSessionInitialization()
        {
            var startTime = DateTimeOffset.UtcNow;

            var directory = CreateExecutionDirectory();

            var session = _manager.StartSession(
                "Execution01",
                directory,
                startTime);

            try
            {
                Assert.True(
                    _manager.HasActiveSession);

                Assert.Same(
                    session,
                    _manager.Current);

                Assert.Equal(
                    "Execution01",
                    session.ExecutionId);

                Assert.Equal(
                    Path.GetFullPath(directory),
                    session.ExecutionDirectory);

                Assert.Equal(
                    startTime,
                    session.StartTime);

                Assert.Equal(
                    0,
                    session.EvidenceRegistry.Count);

                Assert.Equal(
                    0,
                    session.ResultManager.Count);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDuplicateSessionRejection()
        {
            var session = CreateSession();

            try
            {
                Assert.Throws<InvalidOperationException>(() =>
                    CreateSession());

                Assert.Same(
                    session,
                    _manager.Current);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateSessionFinalization()
        {
            var session = CreateSession();

            try
            {
                var completedSession =
                    _manager.EndSession(session);

                Assert.Same(session, completedSession);

                Assert.Null(
                    _manager.Current);

                Assert.False(
                    _manager.HasActiveSession);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateSessionIsolation()
        {
            var firstSession = CreateSession();

            try
            {
                firstSession.EvidenceRegistry.Register(
                    new TestEvidence
                    {
                        TestId = "TC01"
                    });

                firstSession.ResultManager.AddResult(
                    new TestExecutionResult
                    {
                        TestId = "TC01",
                        TestName = "SampleTest",
                        Status = TestStatus.Passed
                    });

                Assert.Equal(
                    1,
                    firstSession.EvidenceRegistry.Count);

                Assert.Equal(
                    1,
                    firstSession.ResultManager.Count);
            }
            finally
            {
                _manager.EndSession(
                    firstSession);
            }

            var secondSession = CreateSession();

            try
            {
                Assert.NotSame(
                    firstSession,
                    secondSession);

                Assert.NotEqual(
                    firstSession.ExecutionId,
                    secondSession.ExecutionId);

                Assert.Equal(
                    0,
                    secondSession.EvidenceRegistry.Count);

                Assert.Equal(
                    0,
                    secondSession.ResultManager.Count);

                Assert.Null(
                    secondSession.EvidenceRegistry
                        .GetEvidence("TC01"));
            }
            finally
            {
                _manager.EndSession(
                    secondSession);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateIncorrectSessionFinalization()
        {
            var activeSession = CreateSession();

            try
            {
                var unrelatedSession = new ReportingSession(
                    Guid.NewGuid().ToString("N"),
                    CreateExecutionDirectory(),
                    DateTimeOffset.UtcNow);

                var result =
                    _manager.EndSession(
                        unrelatedSession);

                Assert.Null(result);

                Assert.True(
                    _manager.HasActiveSession);

                Assert.Same(
                    activeSession,
                    _manager.Current);
            }
            finally
            {
                _manager.EndSession(
                    activeSession);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateRepeatedSessionFinalization()
        {
            var session = CreateSession();

            try
            {
                var firstResult =
                    _manager.EndSession(session);

                var secondResult =
                    _manager.EndSession(session);

                Assert.Same(session, firstResult);

                Assert.Null(secondResult);

                Assert.False(
                    _manager.HasActiveSession);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentSessionInitializationAsync()
        {
            const int totalAttempts = 20;

            try
            {
                var tasks = Enumerable
                    .Range(1, totalAttempts)
                    .Select(_ => Task.Run(() =>
                    {
                        try
                        {
                            return CreateSession();
                        }
                        catch (InvalidOperationException)
                        {
                            return null;
                        }
                    }))
                    .ToArray();

                var results = await Task.WhenAll(tasks);

                var successfulSessions = results
                    .OfType<ReportingSession>()
                    .ToArray();

                var session =
                    Assert.Single(successfulSessions);

                Assert.Same(
                    session,
                    _manager.Current);

                Assert.Equal(
                    totalAttempts - 1,
                    results.Count(result => result is null));
            }
            finally
            {
                var activeSession =
                    _manager.Current;

                if (activeSession is not null)
                {
                    _manager.EndSession(
                        activeSession);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentSessionFinalizationAsync()
        {
            var session = CreateSession();

            try
            {
                const int totalAttempts = 20;

                var tasks = Enumerable
                    .Range(1, totalAttempts)
                    .Select(_ => Task.Run(() =>
                        _manager.EndSession(
                            session)))
                    .ToArray();

                var results = await Task.WhenAll(tasks);

                var completedSessions = results
                    .OfType<ReportingSession>()
                    .ToArray();

                var completedSession =
                    Assert.Single(completedSessions);

                Assert.Same(
                    session,
                    completedSession);

                Assert.Equal(
                    totalAttempts - 1,
                    results.Count(result => result is null));

                Assert.False(
                    _manager.HasActiveSession);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateSessionSummary()
        {
            var session = CreateSession();

            try
            {
                session.ResultManager.AddResult(
                    new TestExecutionResult
                    {
                        TestId = "TC01",
                        TestName = "SuccessfulTest",
                        Status = TestStatus.Passed,
                        Duration = TimeSpan.FromSeconds(2)
                    });

                session.ResultManager.AddResult(
                    new TestExecutionResult
                    {
                        TestId = "TC02",
                        TestName = "FailedTest",
                        Status = TestStatus.Failed,
                        Duration = TimeSpan.FromSeconds(3)
                    });

                var summary = session.CreateSummary(
                    session.StartTime.AddSeconds(6));

                Assert.Equal(
                    session.ExecutionId,
                    summary.ExecutionId);

                Assert.Equal(2, summary.TotalTests);

                Assert.Equal(1, summary.PassedTests);

                Assert.Equal(1, summary.FailedTests);

                Assert.Equal(50d, summary.SuccessRate);

                Assert.Equal(
                    TimeSpan.FromSeconds(6),
                    summary.TotalDuration);

                Assert.Equal(
                    TimeSpan.FromSeconds(5),
                    summary.CumulativeTestDuration);
            }
            finally
            {
                _manager.EndSession(session);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidatePreviousSessionCannotEndCurrentSession()
        {
            var previousSession = CreateSession();

            _manager.EndSession(
                previousSession);

            var currentSession = CreateSession();

            try
            {
                var result =
                    _manager.EndSession(
                        previousSession);

                Assert.Null(result);

                Assert.Same(
                    currentSession,
                    _manager.Current);

                Assert.True(
                    _manager.HasActiveSession);
            }
            finally
            {
                _manager.EndSession(
                    currentSession);
            }
        }

        // TEST HELPERS

        private ReportingSession CreateSession()
        {
            return _manager.StartSession(
                Guid.NewGuid().ToString("N"),
                CreateExecutionDirectory(),
                DateTimeOffset.UtcNow);
        }

        private static string CreateExecutionDirectory()
        {
            return Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                "ReportingSessionTests",
                Guid.NewGuid().ToString("N"));
        }
    }
}