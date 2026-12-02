using System.Collections.Immutable;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace OmenTools.Utils;

public sealed partial class LodestoneSearcher
(
    HttpClient        client,
    CancellationToken cancellationToken
)
{
    private ImmutableDictionary<(string Name, string World), (Task<string?> Task, DateTimeOffset Expires)> queries =
        ImmutableDictionary<(string, string), (Task<string?>, DateTimeOffset)>.Empty;

    public async Task<string?> GetCharacterIDAsync(string name, string world)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(world);
        cancellationToken.ThrowIfCancellationRequested();

        var key        = (name.ToUpperInvariant(), world.ToUpperInvariant());
        var completion = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

        while (true)
        {
            var snapshot = Volatile.Read(ref queries);
            if (snapshot.TryGetValue(key, out var existing) &&
                (!existing.Task.IsCompleted || existing.Expires > DateTimeOffset.UtcNow))
                return await existing.Task.ConfigureAwait(false);

            var now = DateTimeOffset.UtcNow;
            var updated = snapshot.RemoveRange(snapshot.Where(x => x.Value.Task.IsCompleted && x.Value.Expires <= now).Select(x => x.Key))
                                  .SetItem(key, (completion.Task, now.AddMinutes(5)));
            if (ReferenceEquals(Interlocked.CompareExchange(ref queries, updated, snapshot), snapshot))
                break;
        }

        string? characterID = null;

        try
        {
            characterID = await SearchCharacterIDAsync(name, world).ConfigureAwait(false);
            completion.SetResult(characterID);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            completion.SetCanceled(cancellationToken);
        }
        catch (Exception exception)
        {
            completion.SetException(exception);
        }
        finally
        {
            if (characterID == null)
                ImmutableInterlocked.Update
                (
                    ref queries,
                    current => current.TryGetValue(key, out var entry) && ReferenceEquals(entry.Task, completion.Task) ?
                                   current.Remove(key) :
                                   current
                );
        }

        return await completion.Task.ConfigureAwait(false);
    }

    private async Task<string?> SearchCharacterIDAsync(string name, string world)
    {
        var searchURL = $"https://na.finalfantasyxiv.com/lodestone/character/?q={Uri.EscapeDataString(name)}&worldname={Uri.EscapeDataString(world)}";

        for (var page = 1;; page++)
        {
            var html = await client.GetStringAsync($"{searchURL}&page={page}", cancellationToken).ConfigureAwait(false);

            if (!PartsTotalPattern().IsMatch(html))
                throw new InvalidDataException("Lodestone returned an unexpected character search page.");

            foreach (Match anchor in AnchorPattern().Matches(html))
            {
                var attributes = anchor.Groups["attrs"].Value;

                if (!HasClass(attributes, "entry__link"))
                    continue;

                var body       = anchor.Groups["body"].Value;
                var nameMatch  = NamePattern().Match(body);
                var worldMatch = WorldPattern().Match(body);

                if (!nameMatch.Success || !worldMatch.Success)
                    continue;

                var characterName  = CleanText(nameMatch.Groups["value"].Value);
                var characterWorld = CleanText(worldMatch.Groups["value"].Value).Split('[')[0].Trim();

                if (!string.Equals(characterName,  name,  StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(characterWorld, world, StringComparison.OrdinalIgnoreCase))
                    continue;

                var path = HrefPattern().Match(attributes).Groups["value"].Value.Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (path is not ["lodestone", "character", var id]                                         ||
                    !uint.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var numericID) ||
                    numericID == 0)
                    throw new InvalidDataException("Lodestone returned an invalid character ID.");

                return id;
            }

            if (!HasNextPage(html))
                return null;

            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
        }
    }

    private static bool HasNextPage(string html)
    {
        foreach (Match anchor in AnchorPattern().Matches(html))
        {
            var attributes = anchor.Groups["attrs"].Value;

            if (HasClass(attributes, "btn__pager__next") && !HasClass(attributes, "btn__pager__no"))
                return true;
        }

        return false;
    }

    private static string CleanText(string html) =>
        WebUtility.HtmlDecode(HtmlTagPattern().Replace(html, string.Empty)).Trim();

    private static bool HasClass(string attributes, string className)
    {
        var match = ClassPattern().Match(attributes);

        return match.Success &&
               match.Groups["value"].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains(className);
    }

    [GeneratedRegex("""<a\b(?<attrs>[^>]*)>(?<body>[\s\S]*?)</a>""")]
    private static partial Regex AnchorPattern();

    [GeneratedRegex("""<p class="entry__name">(?<value>[\s\S]*?)</p>""")]
    private static partial Regex NamePattern();

    [GeneratedRegex("""<p class="entry__world">(?<value>[\s\S]*?)</p>""")]
    private static partial Regex WorldPattern();

    [GeneratedRegex("""\bhref\s*=\s*"(?<value>[^"]*)""")]
    private static partial Regex HrefPattern();

    [GeneratedRegex("""\bclass\s*=\s*"(?<value>[^"]*)""")]
    private static partial Regex ClassPattern();

    [GeneratedRegex("""\bclass\s*=\s*"[^"]*\bparts__total(?![\w-])""")]
    private static partial Regex PartsTotalPattern();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex HtmlTagPattern();
}
