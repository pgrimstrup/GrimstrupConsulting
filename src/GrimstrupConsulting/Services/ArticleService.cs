using System.Globalization;
using Markdig;

namespace GrimstrupConsulting.Services;

public record Article(
    string Slug,
    string Title,
    DateOnly Published,
    string Summary,
    string? Author,
    string Html,
    int ReadingMinutes)
{
    public string PublishedDisplay =>
        Published.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-NZ"));
}

/// <summary>
/// Loads Insights articles from Markdown files in Content/Insights.
/// The file name (without .md) is the URL slug. Each file starts with a header block:
/// <code>
/// ---
/// title: Article title
/// date: 2026-12-04
/// summary: One or two sentences shown on the Insights page.
/// author: Optional author name
/// ---
/// </code>
/// Articles dated in the future are hidden until that date.
/// </summary>
public class ArticleService(IHostEnvironment environment, ILogger<ArticleService> logger)
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UseBootstrap()
        .Build();

    private readonly string _folder = Path.Combine(environment.ContentRootPath, "Content", "Insights");
    private string _stamp = "";
    private IReadOnlyList<Article> _articles = [];

    public IReadOnlyList<Article> GetAll()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        return Load().Where(a => a.Published <= today).ToList();
    }

    public Article? Find(string slug) =>
        GetAll().FirstOrDefault(a => string.Equals(a.Slug, slug, StringComparison.OrdinalIgnoreCase));

    private IReadOnlyList<Article> Load()
    {
        if (!Directory.Exists(_folder))
        {
            return [];
        }

        // Reload only when a file is added, removed or edited.
        var files = Directory.GetFiles(_folder, "*.md");
        var stamp = string.Join('|', files.Select(f => $"{f}:{File.GetLastWriteTimeUtc(f).Ticks}"));
        if (stamp == _stamp)
        {
            return _articles;
        }

        var articles = new List<Article>();
        foreach (var file in files)
        {
            try
            {
                var article = Parse(file);
                if (article is not null)
                {
                    articles.Add(article);
                }
            }
            catch (IOException ex)
            {
                logger.LogError(ex, "Could not read article {File}.", file);
            }
        }

        _articles = articles.OrderByDescending(a => a.Published).ThenBy(a => a.Title).ToList();
        _stamp = stamp;
        return _articles;
    }

    private Article? Parse(string file)
    {
        var text = File.ReadAllText(file).ReplaceLineEndings("\n");
        var meta = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var body = text;

        if (text.StartsWith("---\n"))
        {
            var end = text.IndexOf("\n---\n", 3, StringComparison.Ordinal);
            if (end > 0)
            {
                foreach (var line in text[4..end].Split('\n'))
                {
                    var colon = line.IndexOf(':');
                    if (colon > 0)
                    {
                        meta[line[..colon].Trim()] = line[(colon + 1)..].Trim();
                    }
                }
                body = text[(end + 5)..];
            }
        }

        if (!meta.TryGetValue("title", out var title) ||
            !meta.TryGetValue("date", out var dateText) ||
            !DateOnly.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            logger.LogWarning("Skipping article {File}: it needs a header with 'title' and 'date' (yyyy-MM-dd).", file);
            return null;
        }

        var words = body.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

        return new Article(
            Slug: Path.GetFileNameWithoutExtension(file).ToLowerInvariant(),
            Title: title,
            Published: date,
            Summary: meta.GetValueOrDefault("summary", ""),
            Author: meta.GetValueOrDefault("author"),
            Html: Markdown.ToHtml(body, Pipeline),
            ReadingMinutes: Math.Max(1, (int)Math.Round(words / 220.0)));
    }
}
