using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace RetroArr.Core.Indexers
{
    public static class RomsGamesSearch
    {
        private static readonly Uri Site = new("https://www.romsgames.net/");
        private static readonly Regex RomPath = new(@"\A/[a-z0-9-]+-rom-[a-z0-9-]+/\z");
        private static readonly Regex TitleSeparators = new(@"[^\p{L}\p{N}]+");

        public static async Task<Uri?> FindPageAsync(HttpClient client, string title, string? platform, CancellationToken cancellationToken)
        {
            var console = platform switch
            {
                "nes" => "NES",
                "snes" => "SNES",
                "n64" => "N64",
                "gamecube" => "GameCube",
                "wii" => "WII",
                "gb" => "GB",
                "gba" => "GBA",
                "nds" => "NDS",
                "psp" => "PSP",
                "megadrive" => "SG",
                "dreamcast" => "DC",
                _ => null
            };

            var normalizedTitle = NormalizeTitle(title);
            if (console == null || normalizedTitle.Length == 0)
            {
                return null;
            }

            var request = new Uri(Site, "search/hint/?q=" + Uri.EscapeDataString(title));
            var hints = await client.GetFromJsonAsync<Hint[]>(request, cancellationToken);
            var match = hints?.FirstOrDefault(hint => hint.Type == "rom" &&
                string.Equals(hint.ConsoleShortTitle, console, StringComparison.OrdinalIgnoreCase) &&
                hint.Name != null && NormalizeTitle(hint.Name) == normalizedTitle &&
                hint.Url != null && RomPath.IsMatch(hint.Url));

            return match?.Url is string path ? new Uri(Site, path) : null;
        }

        private static string NormalizeTitle(string title) => TitleSeparators.Replace(title, " ").Trim().ToUpperInvariant();

        private sealed record Hint(string? Name, string? Type, string? Url, string? ConsoleShortTitle);
    }
}
