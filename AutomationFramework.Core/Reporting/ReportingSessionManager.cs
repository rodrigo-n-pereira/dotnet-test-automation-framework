namespace AutomationFramework.Core.Reporting
{
    public sealed class ReportingSessionManager
    {
        public static ReportingSessionManager Shared { get; } =
            new();

        private readonly object _syncLock = new();

        private ReportingSession? _currentSession;

        public ReportingSession? Current
        {
            get
            {
                lock (_syncLock)
                {
                    return _currentSession;
                }
            }
        }

        public bool HasActiveSession
        {
            get
            {
                lock (_syncLock)
                {
                    return _currentSession is not null;
                }
            }
        }

        public ReportingSession StartSession(
            string executionId,
            string executionDirectory,
            DateTimeOffset startTime)
        {
            lock (_syncLock)
            {
                if (_currentSession is not null)
                {
                    throw new InvalidOperationException(
                        "A reporting session is already active.");
                }

                _currentSession = new ReportingSession(
                    executionId,
                    executionDirectory,
                    startTime);

                return _currentSession;
            }
        }

        public ReportingSession? EndSession(
            ReportingSession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            lock (_syncLock)
            {
                if (!ReferenceEquals(
                    _currentSession, session))
                {
                    return null;
                }

                var completedSession = _currentSession;

                _currentSession = null;

                return completedSession;
            }
        }
    }
}