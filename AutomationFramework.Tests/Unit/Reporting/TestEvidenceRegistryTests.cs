using AutomationFramework.Core.Reporting;

namespace AutomationFramework.Tests.Unit.Reporting
{
    public class TestEvidenceRegistryTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateEvidenceRegistration()
        {
            var registry = new TestEvidenceRegistry();

            var evidence = CreateEvidence("TC01");

            registry.Register(evidence);

            var registeredEvidence =
                registry.GetEvidence("TC01");

            Assert.NotNull(registeredEvidence);

            Assert.Equal(1, registry.Count);

            Assert.Equal(
                evidence.TestId,
                registeredEvidence.TestId);

            Assert.Equal(
                evidence.Environment,
                registeredEvidence.Environment);

            Assert.Equal(
                evidence.Browser,
                registeredEvidence.Browser);

            Assert.Equal(
                evidence.EvidenceDirectory,
                registeredEvidence.EvidenceDirectory);

            Assert.Equal(
                evidence.Screenshots.ToArray(),
                registeredEvidence.Screenshots.ToArray());

            Assert.Equal(
                evidence.Videos.ToArray(),
                registeredEvidence.Videos.ToArray());

            Assert.Equal(
                evidence.LogPath,
                registeredEvidence.LogPath);

            Assert.Equal(
                evidence.TracePath,
                registeredEvidence.TracePath);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDuplicateEvidenceRejection()
        {
            var registry = new TestEvidenceRegistry();

            registry.Register(CreateEvidence("TC01"));

            var exception =
                Assert.Throws<InvalidOperationException>(() =>
                    registry.Register(CreateEvidence("TC01")));

            Assert.Contains("TC01", exception.Message);

            Assert.Equal(1, registry.Count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateMissingEvidence()
        {
            var registry = new TestEvidenceRegistry();

            Assert.Null(
                registry.GetEvidence("NonExistingTest"));

            Assert.Null(
                registry.RemoveEvidence("NonExistingTest"));

            Assert.Equal(0, registry.Count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateEvidenceRemoval()
        {
            var registry = new TestEvidenceRegistry();

            registry.Register(CreateEvidence("TC01"));

            registry.Register(CreateEvidence("TC02"));

            var removedEvidence =
                registry.RemoveEvidence("TC01");

            Assert.NotNull(removedEvidence);

            Assert.Equal("TC01", removedEvidence.TestId);

            Assert.Null(registry.GetEvidence("TC01"));

            Assert.NotNull(registry.GetEvidence("TC02"));

            Assert.Null(registry.RemoveEvidence("TC01"));

            Assert.Equal(1, registry.Count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateRegistryClear()
        {
            var registry = new TestEvidenceRegistry();

            registry.Register(CreateEvidence("TC01"));

            registry.Register(CreateEvidence("TC02"));

            registry.Register(CreateEvidence("TC03"));

            Assert.Equal(3, registry.Count);

            registry.Clear();

            Assert.Equal(0, registry.Count);

            Assert.Null(registry.GetEvidence("TC01"));

            Assert.Null(registry.GetEvidence("TC02"));

            Assert.Null(registry.GetEvidence("TC03"));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentRegistrationAsync()
        {
            var registry = new TestEvidenceRegistry();

            const int totalTests = 100;

            var tasks = Enumerable
                .Range(1, totalTests)
                .Select(index => Task.Run(() =>
                {
                    var testId = $"TC{index:D3}";

                    registry.Register(
                        CreateEvidence(testId));
                }))
                .ToArray();

            await Task.WhenAll(tasks);

            Assert.Equal(totalTests, registry.Count);

            for (var index = 1; index <= totalTests; index++)
            {
                var testId = $"TC{index:D3}";

                var evidence =
                    registry.GetEvidence(testId);

                Assert.NotNull(evidence);

                Assert.Equal(testId, evidence.TestId);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateEvidenceCollectionIntegrity()
        {
            var registry = new TestEvidenceRegistry();

            var screenshots = new List<string>
            {
                "001_HomePage.png"
            };

            var videos = new List<string>
            {
                "execution.webm"
            };

            var evidence = new TestEvidence
            {
                TestId = "TC01",
                Screenshots = screenshots,
                Videos = videos
            };

            registry.Register(evidence);

            // Modify the original collections.
            screenshots.Add("002_Unexpected.png");

            videos.Clear();

            var registeredEvidence =
                registry.GetEvidence("TC01");

            Assert.NotNull(registeredEvidence);

            Assert.Single(
                registeredEvidence.Screenshots);

            Assert.Equal(
                "001_HomePage.png",
                registeredEvidence.Screenshots[0]);

            Assert.Single(
                registeredEvidence.Videos);

            Assert.Equal(
                "execution.webm",
                registeredEvidence.Videos[0]);

            var registeredScreenshots =
                Assert.IsAssignableFrom<IList<string>>(
                    registeredEvidence.Screenshots);

            var registeredVideos =
                Assert.IsAssignableFrom<IList<string>>(
                    registeredEvidence.Videos);

            Assert.True(registeredScreenshots.IsReadOnly);

            Assert.True(registeredVideos.IsReadOnly);

            Assert.Throws<NotSupportedException>(() =>
                registeredScreenshots.Add("Invalid.png"));

            Assert.Throws<NotSupportedException>(() =>
                registeredVideos.Clear());
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateRegistryIsolation()
        {
            var firstRegistry =
                new TestEvidenceRegistry();

            var secondRegistry =
                new TestEvidenceRegistry();

            firstRegistry.Register(
                CreateEvidence("TC01"));

            Assert.Equal(1, firstRegistry.Count);

            Assert.Equal(0, secondRegistry.Count);

            Assert.Null(
                secondRegistry.GetEvidence("TC01"));

            secondRegistry.Register(
                CreateEvidence("TC01"));

            firstRegistry.Clear();

            Assert.Equal(0, firstRegistry.Count);

            Assert.Equal(1, secondRegistry.Count);

            Assert.NotNull(
                secondRegistry.GetEvidence("TC01"));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateInvalidEvidenceRejection()
        {
            var registry = new TestEvidenceRegistry();

            Assert.Throws<ArgumentNullException>(() =>
                registry.Register(null!));

            Assert.Throws<ArgumentException>(() =>
                registry.Register(new TestEvidence
                {
                    TestId = string.Empty
                }));

            Assert.Throws<ArgumentException>(() =>
                registry.Register(new TestEvidence
                {
                    TestId = "   "
                }));

            Assert.Equal(0, registry.Count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentEvidenceRemovalAsync()
        {
            var registry = new TestEvidenceRegistry();

            registry.Register(CreateEvidence("TC01"));

            const int totalAttempts = 20;

            var tasks = Enumerable
                .Range(1, totalAttempts)
                .Select(_ => Task.Run(() =>
                    registry.RemoveEvidence("TC01")))
                .ToArray();

            var results = await Task.WhenAll(tasks);

            var removedEvidences = results
                .OfType<TestEvidence>()
                .ToArray();

            var removedEvidence =
                Assert.Single(removedEvidences);

            Assert.Equal("TC01", removedEvidence.TestId);

            Assert.Equal(0, registry.Count);
        }

        // SAMPLE EVIDENCE DATA

        private static TestEvidence CreateEvidence(
            string testId)
        {
            var directory = Path.Combine(
                "Artifacts",
                testId);

            return new TestEvidence
            {
                TestId = testId,

                Environment = "QA",

                Browser = "Chromium",

                EvidenceDirectory = directory,

                Screenshots = new[]
                {
                    Path.Combine(
                        directory,
                        "Screenshots",
                        "001_HomePage.png")
                },

                Videos = new[]
                {
                    Path.Combine(
                        directory,
                        "Videos",
                        "execution.webm")
                },

                LogPath = Path.Combine(
                    directory,
                    "execution.log"),

                TracePath = Path.Combine(
                    directory,
                    "Traces",
                    "trace.zip")
            };
        }
    }
}