
using Microsoft.Playwright;
using AutomationFramework.Core.Evidence;

namespace AutomationFramework.Web.Helpers
{
    public class VideoHelper
    {
        private readonly EvidenceManager _evidenceManager;

        public VideoHelper(EvidenceManager evidenceManager)
        {
            _evidenceManager = evidenceManager;
        }

        public string CreateTemporaryDirectory()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(directory);

            return directory;
        }

        public async Task<string?> ProcessVideoAsync(
            IVideo? video,
            bool testFailed)
        {
            if (video is null)
                return null;

            if (!testFailed)
            {
                await video.DeleteAsync();

                return null;
            }

            var videoDirectory =
                _evidenceManager.GetVideoDirectory();

            var videoPath = Path.Combine(
                videoDirectory,
                "Execution_Failed.webm");

            await video.SaveAsAsync(videoPath);

            await video.DeleteAsync();

            return videoPath;
        }

        public void DeleteTemporaryDirectory(
            string? directory)
        {
            if (!string.IsNullOrWhiteSpace(directory) &&
                Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
