using NUnit.Framework;
using RetroArr.Core.Download;
using RetroArr.Core.Games;

namespace RetroArr.Core.Test.Download
{
    public class PostDownloadTitleMatchTest
    {
        [TestCase("Super Mario Galaxy 2", "Super Mario Galaxy + Super Mario Galaxy 2", "Super Mario Galaxy 2", 2)]
        [TestCase("the legend of zelda tears of the kingdom", "Zelda Collection", "The Legend of Zelda: Tears of the Kingdom", 2)]
        [TestCase("Graveyard Keeper 2", "Graveyard Keeper", "Graveyard Keeper: Better Save Soul", 1)]
        [TestCase("...", "First result", "---", 1)]
        public void PrefersExactNormalizedTitleAndOtherwiseKeepsRanking(string query, string first, string second, int expectedId)
        {
            var results = new[]
            {
                new Game { Title = first, IgdbId = 1 },
                new Game { Title = second, IgdbId = 2 }
            };

            Assert.That(PostDownloadProcessor.FindBestTitleMatch(results, query)?.IgdbId, Is.EqualTo(expectedId));
        }

        [Test]
        public void ReturnsNoMatchWhenSearchIsEmpty()
        {
            Assert.That(PostDownloadProcessor.FindBestTitleMatch(System.Array.Empty<Game>(), "Super Mario Galaxy 2"), Is.Null);
        }
    }
}
