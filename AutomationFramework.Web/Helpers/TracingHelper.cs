using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;

namespace AutomationFramework.Web.Helpers
{
    public class TracingHelper
    {
        private readonly IBrowserContext _context;
        private readonly EvidenceManager _evidenceManager;
        private readonly TestSettings _settings;

        private bool _isTracingStarted;

        public TracingHelper(
            IBrowserContext context,
            EvidenceManager evidenceManager,
            TestSettings? settings = null)
        {
            _context = context;
            _evidenceManager = evidenceManager;

            _settings = settings ??
                ConfigurationManager.Settings;
        }

        public async Task StartAsync()
        {
            if (!_settings.EnableTracing || _isTracingStarted)
                return;

            await _context.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            _isTracingStarted = true;
        }

        public async Task StopAsync(bool testFailed)
        {
            if (!_isTracingStarted)
                return;

            if (testFailed)
            {
                await _context.Tracing.StopAsync(new()
                {
                    Path = _evidenceManager.GetTracePath()
                });
            }
            else
            {
                await _context.Tracing.StopAsync();
            }

            _isTracingStarted = false;
        }
    }
}