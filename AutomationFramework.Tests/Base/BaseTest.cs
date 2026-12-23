using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;
using AutomationFramework.Core.Logging;
using AutomationFramework.Core.Reporting;
using AutomationFramework.Web.Browsers;
using AutomationFramework.Web.Helpers;
using AutomationFramework.Web.Factories;
using AutomationFramework.Web.Pages;
using System.Diagnostics;

namespace AutomationFramework.Tests.Base
{
    public abstract class BaseTest : IAsyncLifetime
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;

        private EvidenceManager? _evidenceManager;
        private ScreenshotHelper? _screenshotHelper;
        private VideoHelper? _videoHelper;
        private TracingHelper? _tracingHelper;
        private PageFactory? _pageFactory;

        private ITestLogger? _logger;
        private ReportingSession? _reportingSession;
        private string? _testId;

        private readonly Stopwatch _stopwatch = new();

        private IVideo? _video;
        private string? _temporaryVideoDirectory;

        protected IPage Page { get; private set; } = null!;
        protected ITestLogger? Logger => _logger;

        protected TestSettings Settings =>
            ConfigurationManager.Settings;

        public async ValueTask InitializeAsync()
        {
            _stopwatch.Start();

            _reportingSession = ReportingSessionManager.Shared.Current;
            _testId = TestContext.Current.Test?.UniqueID;

            var testName =
                TestContext.Current.Test?.TestDisplayName
                ?? "UnknownTest";

            TestContext.Current.TestOutputHelper?.WriteLine(
                $"Test name: {testName}");

            _evidenceManager = new EvidenceManager(
                testName,
                _reportingSession?.ExecutionDirectory);

            if (Settings.EnableLogging)
            {
                try
                {
                    _logger = new TestLogger(
                        _evidenceManager.GetLogPath(),
                        Settings.MinimumLogLevel);
                }
                catch (Exception exception)
                {
                    Console.Error.WriteLine(
                        $"Failed to initialize logger: {exception.Message}");
                }
            }

            WriteLog(logger =>
                logger.Info("Test execution started."));

            WriteLog(logger =>
                logger.Info($"Test: {testName}"));

            WriteLog(logger =>
                logger.Info($"Environment: {Settings.Environment}"));

            WriteLog(logger =>
                logger.Info($"Browser: {Settings.Browser}"));

            WriteLog(logger =>
                logger.Debug($"Headless: {Settings.Headless}"));

            try
            {
                _playwright = await Playwright.CreateAsync();

                WriteLog(logger =>
                    logger.Debug("Playwright initialized."));

                _browser = await BrowserFactory
                    .CreateBrowserAsync(_playwright);

                WriteLog(logger =>
                    logger.Info("Browser initialized."));

                await InitializeContextAsync();
            }
            catch (Exception exception)
            {
                WriteLog(logger =>
                    logger.Error(
                        "Failed to initialize test execution.",
                        exception));

                throw;
            }
        }

        private async Task InitializeContextAsync()
        {
            _videoHelper = new VideoHelper(_evidenceManager!);

            var options = new BrowserNewContextOptions();

            if (Settings.RecordVideoOnFailure)
            {
                _temporaryVideoDirectory =
                    _videoHelper.CreateTemporaryDirectory();

                options.RecordVideoDir =
                    _temporaryVideoDirectory;

                options.RecordVideoSize = new()
                {
                    Width = 1280,
                    Height = 720
                };

                WriteLog(logger =>
                    logger.Debug(
                        "Temporary video recording enabled."));
            }

            _context = await _browser!.NewContextAsync(options);

            WriteLog(logger =>
                logger.Debug("Browser context initialized."));

            await InitializeTracingAsync();

            Page = await _context.NewPageAsync();

            _video = Page.Video;

            Page.SetDefaultTimeout(
                Settings.DefaultTimeout);

            Page.SetDefaultNavigationTimeout(
                Settings.NavigationTimeout);

            _screenshotHelper = new ScreenshotHelper(
                Page, _evidenceManager!);

            _pageFactory = new PageFactory(Page, Logger);

            WriteLog(logger =>
                logger.Debug("Page Factory initialized."));

            WriteLog(logger =>
                logger.Info("Page initialized successfully."));
        }

        private async Task InitializeTracingAsync()
        {
            if (!Settings.EnableTracing)
                return;

            try
            {
                var tracingHelper = new TracingHelper(
                    _context!, _evidenceManager!);

                await tracingHelper.StartAsync();
                _tracingHelper = tracingHelper;

                WriteLog(logger =>
                    logger.Debug("Playwright tracing started."));
            }
            catch (Exception exception)
            {
                WriteLog(logger =>
                    logger.Error("Failed to start tracing.", exception));

                Console.Error.WriteLine(
                    $"Failed to start tracing: {exception.Message}");
            }
        }

        private async Task FinalizeTracingAsync(bool testFailed)
        {
            if (_tracingHelper is null)
                return;

            try
            {
                await _tracingHelper.StopAsync(testFailed);

                if (testFailed)
                {
                    WriteLog(logger =>
                        logger.Info("Playwright trace saved: Traces/trace.zip"));
                }
                else
                {
                    WriteLog(logger =>
                        logger.Debug("Playwright trace discarded."));
                }
            }
            catch (Exception exception)
            {
                WriteLog(logger =>
                    logger.Error("Failed to finalize tracing.", exception));

                Console.Error.WriteLine(
                    $"Failed to finalize tracing: {exception.Message}");
            }
        }

        protected T CreatePage<T>() where T : BasePage
        {
            if (_pageFactory is null)
            {
                throw new InvalidOperationException(
                    "Page Factory has not been initialized.");
            }

            WriteLog(logger => logger.Debug(
                $"Creating Page Object: {typeof(T).Name}"));

            return _pageFactory.CreatePage<T>();
        }

        protected async Task<string?> CaptureScreenshotAsync(
            string evidenceName)
        {
            if (!Settings.CaptureScreenshot)
                return null;

            if (_screenshotHelper is null)
            {
                throw new InvalidOperationException(
                    "Screenshot helper has not been initialized.");
            }

            var screenshotPath = await _screenshotHelper
                .CaptureAsync(evidenceName);

            if (screenshotPath is not null)
            {
                WriteLog(logger =>
                    logger.Info(
                        $"Screenshot captured: {evidenceName}"));
            }

            return screenshotPath;
        }

        private void WriteLog(Action<ITestLogger> logAction)
        {
            if (_logger is null)
                return;

            try
            {
                logAction(_logger);
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(
                    $"Failed to write log: {exception.Message}");
            }
        }

        public async ValueTask DisposeAsync()
        {
            var testState = TestContext.Current.TestState;

            var testResult = testState?.Result;

            bool testFailed =
                testResult == TestResult.Failed;

            TestContext.Current.TestOutputHelper?.WriteLine(
                $"Test result: {testResult?.ToString() ?? "Unavailable"}");

            try
            {
                if (testFailed)
                {
                    WriteLog(logger =>
                        logger.Error("Test execution failed."));

                    if (testState?.ExceptionTypes is not null)
                    {
                        foreach (var exceptionType in testState.ExceptionTypes)
                        {
                            WriteLog(logger =>
                                logger.Error(
                                    $"Exception type: {exceptionType}"));
                        }
                    }

                    if (testState?.ExceptionMessages is not null)
                    {
                        foreach (var message in testState.ExceptionMessages)
                        {
                            WriteLog(logger =>
                                logger.Error(
                                    $"Exception message: {message}"));
                        }
                    }

                    if (testState?.ExceptionStackTraces is not null)
                    {
                        foreach (var stackTrace in testState.ExceptionStackTraces)
                        {
                            WriteLog(logger =>
                                logger.Error(
                                    $"Stack trace: {stackTrace}"));
                        }
                    }
                }

                if (testFailed &&
                    Page is not null &&
                    !Page.IsClosed)
                {
                    try
                    {
                        await CaptureScreenshotAsync("Failure");
                    }
                    catch (Exception evidenceException)
                    {
                        WriteLog(logger =>
                            logger.Error(
                                "Failed to capture screenshot.",
                                evidenceException));

                        Console.Error.WriteLine(
                            $"Failed to capture screenshot: " +
                            $"{evidenceException.Message}");
                    }
                }

                await FinalizeTracingAsync(testFailed);

                if (_context is not null)
                {
                    await _context.CloseAsync();

                    WriteLog(logger =>
                        logger.Debug("Browser context closed."));
                }

                if (_videoHelper is not null)
                {
                    try
                    {
                        await _videoHelper.ProcessVideoAsync(
                            _video, testFailed);

                        if (Settings.RecordVideoOnFailure &&
                            _video is not null)
                        {
                            WriteLog(logger =>
                                logger.Debug(
                                    "Video processing completed."));
                        }
                    }
                    catch (Exception videoException)
                    {
                        WriteLog(logger =>
                            logger.Error(
                                "Failed to process video.",
                                videoException));

                        Console.Error.WriteLine(
                            $"Failed to process video: " +
                            $"{videoException.Message}");
                    }
                }
            }
            catch (Exception exception)
            {
                WriteLog(logger =>
                    logger.Error(
                        "Failed during test cleanup.",
                        exception));

                throw;
            }
            finally
            {
                try
                {
                    if (_browser is not null)
                    {
                        await _browser.CloseAsync();

                        WriteLog(logger =>
                            logger.Info("Browser closed."));
                    }
                }
                finally
                {
                    try
                    {
                        _playwright?.Dispose();

                        try
                        {
                            _videoHelper?.DeleteTemporaryDirectory(
                                _temporaryVideoDirectory);
                        }
                        catch (Exception cleanupException)
                        {
                            WriteLog(logger =>
                                logger.Error(
                                    "Failed to delete temporary directory.",
                                    cleanupException));

                            Console.Error.WriteLine(
                                $"Failed to delete temporary directory: " +
                                $"{cleanupException.Message}");
                        }
                    }
                    finally
                    {
                        _stopwatch.Stop();

                        WriteLog(logger =>
                            logger.Info(
                                $"Test result before cleanup: " +
                                $"{testResult?.ToString() ?? "Unavailable"}"));

                        WriteLog(logger =>
                            logger.Info(
                                $"Duration: " +
                                $"{_stopwatch.Elapsed.TotalSeconds:F2} seconds"));

                        WriteLog(logger =>
                            logger.Info("Test cleanup finished."));

                        RegisterTestEvidence();
                    }
                }
            }
        }

        private void RegisterTestEvidence()
        {
            if (_reportingSession is null ||
                _evidenceManager is null ||
                string.IsNullOrWhiteSpace(_testId))
                return;

            try
            {
                _reportingSession.EvidenceRegistry.Register(
                    new TestEvidence
                    {
                        TestId = _testId,
                        Environment = Settings.Environment,
                        Browser = Settings.Browser,
                        EvidenceDirectory = _evidenceManager.TestDirectory,
                        Screenshots = _evidenceManager.GetScreenshots().ToArray(),
                        Videos = _evidenceManager.GetVideos().ToArray(),
                        LogPath = _evidenceManager.GetExistingLogPath(),
                        TracePath = _evidenceManager.GetExistingTracePath()
                    });
            }
            catch (Exception exception)
            {
                WriteLog(logger => logger.Error(
                    "Failed to register test evidence.", exception));

                Console.Error.WriteLine(
                    $"Failed to register test evidence: {exception.Message}");
            }
        }

    }
}