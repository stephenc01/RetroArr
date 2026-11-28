using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RetroArr.Core.Indexers;

namespace RetroArr.Core.Test.Indexers
{
    public class RomsGamesSearchTest
    {
        [TestCase("snes", "https://www.romsgames.net/super-nintendo-rom-super-mario-world/")]
        [TestCase("gba", null)]
        [TestCase("pc", null)]
        public async Task FindsOnlyExactMatchesForTheRequestedConsole(string platform, string? expected)
        {
            using var client = new HttpClient(new SearchResponseHandler());
            var page = await RomsGamesSearch.FindPageAsync(client, "Super Mario World", platform, CancellationToken.None);

            Assert.That(page?.AbsoluteUri, Is.EqualTo(expected));
        }

        private sealed class SearchResponseHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Assert.That(request.RequestUri?.AbsoluteUri, Is.EqualTo("https://www.romsgames.net/search/hint/?q=Super%20Mario%20World"));
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""
                        [
                          {"name":"Super Mario World","type":"rom","consoleShortTitle":"SNES","url":"//example.com/fake-rom-link/"},
                          {"name":"Super Mario Advance 2: Super Mario World","type":"rom","consoleShortTitle":"GBA","url":"/gameboy-advance-rom-super-mario-advance-2/"},
                          {"name":"Super Mario World","type":"rom","consoleShortTitle":"SNES","url":"/super-nintendo-rom-super-mario-world/"}
                        ]
                        """)
                });
            }
        }
    }
}
