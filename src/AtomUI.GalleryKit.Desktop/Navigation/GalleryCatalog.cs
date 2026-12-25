using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Localization;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Navigation;

/// <summary>Optional product metadata for the shared search and preview index.</summary>
public sealed class GalleryCatalogOptions
{
    /// <summary>Optional page that presents a category when its navigation group opens.</summary>
    public EntityKey? CategoryPageKey { get; set; }

    internal Dictionary<EntityKey, GalleryCatalogMetadata> Entries { get; } = new();

    /// <summary>
    /// Describes a page of the navigation tree. Preview factories create lightweight, independent
    /// controls and are never invoked by search or configuration validation.
    /// </summary>
    public void Describe(EntityKey key, string technicalName, IEnumerable<string>? aliases = null,
                         Func<Control>? createPreview = null, int? featuredOrder = null)
    {
        if (string.IsNullOrWhiteSpace(key.Value) || string.IsNullOrWhiteSpace(technicalName))
        {
            throw new GalleryConfigurationException("A catalog entry requires a route key and technical name.");
        }

        var names = aliases?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray() ?? [];
        if (!Entries.TryAdd(key, new GalleryCatalogMetadata(technicalName.Trim(), names, createPreview, featuredOrder)))
        {
            throw new GalleryConfigurationException($"Duplicate gallery catalog key '{key}'.");
        }
    }
}

internal sealed record GalleryCatalogMetadata(string TechnicalName, string[] Aliases,
                                              Func<Control>? CreatePreview, int? FeaturedOrder);

/// <summary>One registered page with a localized label and an optional preview.</summary>
public sealed class GalleryCatalogEntry
{
    private readonly GalleryNavigationNode _page;
    private readonly GalleryCatalogMetadata _metadata;

    internal GalleryCatalogEntry(GalleryNavigationNode page, GalleryNavigationNode? category, GalleryCatalogMetadata? metadata)
    {
        _page = page;
        Category = category;
        _metadata = metadata ?? new GalleryCatalogMetadata(page.Key.Value, [], null, null);
    }

    /// <summary>The stable key used by navigation and the route registry.</summary>
    public EntityKey Key => _page.Key;

    /// <summary>Immediate parent category, or null for a top-level page.</summary>
    public GalleryNavigationNode? Category { get; }

    /// <summary>The technical name, independent of the current language.</summary>
    public string TechnicalName => _metadata.TechnicalName;

    /// <summary>Sort order in the featured view, or null for ordinary entries.</summary>
    public int? FeaturedOrder => _metadata.FeaturedOrder;

    /// <summary>Whether the product provides a lightweight preview factory.</summary>
    public bool IsPreviewAvailable => _metadata.CreatePreview is not null;

    /// <summary>Creates a preview on demand without creating a routed page.</summary>
    public Control? CreatePreview() => _metadata.CreatePreview?.Invoke();

    /// <summary>The current single-language label. Resolve again when the language changes.</summary>
    public string DisplayName
    {
        get
        {
            var value = _page.Header is IGalleryLocalizedText localized ? localized.Resolve() : _page.Header;
            return value is string text && !string.IsNullOrWhiteSpace(text)
                ? text.ReplaceLineEndings(" ").Trim() : TechnicalName;
        }
    }

    internal int Rank(string query)
    {
        var rank = Math.Min(Match(DisplayName), Match(TechnicalName));
        foreach (var alias in _metadata.Aliases)
        {
            rank = Math.Min(rank, Match(alias));
        }
        return rank;

        int Match(string value)
        {
            var index = value.IndexOf(query, StringComparison.OrdinalIgnoreCase);
            return index < 0 ? 3 : index > 0 ? 2 : value.Length == query.Length ? 0 : 1;
        }
    }
}

/// <summary>Read-only page projection shared by sidebar search and catalog views.</summary>
public sealed class GalleryCatalog
{
    private readonly Dictionary<EntityKey, GalleryCatalogEntry> _byKey = new();

    /// <summary>All visible pages in navigation order, including top-level pages.</summary>
    public IReadOnlyList<GalleryCatalogEntry> Pages { get; }

    /// <summary>All component pages under categories in navigation order.</summary>
    public IReadOnlyList<GalleryCatalogEntry> Components { get; }

    /// <summary>Registered category page route, or null when categories do not have a page.</summary>
    public EntityKey? CategoryPageKey { get; }

    internal GalleryCatalog(IReadOnlyList<GalleryNavigationNode> nodes, GalleryCatalogOptions options)
    {
        var pages = new List<GalleryCatalogEntry>();
        Visit(nodes, null);
        foreach (var key in options.Entries.Keys)
        {
            if (!_byKey.ContainsKey(key))
            {
                throw new GalleryConfigurationException($"Catalog key '{key}' must identify a page in navigation.");
            }
        }

        if (options.CategoryPageKey is { } keyForGroups && !_byKey.ContainsKey(keyForGroups))
        {
            throw new GalleryConfigurationException($"Category page '{keyForGroups}' is missing from navigation.");
        }
        CategoryPageKey = options.CategoryPageKey;
        Pages = pages.AsReadOnly();
        Components = Array.AsReadOnly(pages.Where(x => x.Category is not null).ToArray());

        void Visit(IReadOnlyList<GalleryNavigationNode> children, GalleryNavigationNode? category)
        {
            foreach (var child in children)
            {
                if (child.IsRoute)
                {
                    var page = new GalleryCatalogEntry(child, category, options.Entries.GetValueOrDefault(child.Key));
                    _byKey.Add(child.Key, page);
                    pages.Add(page);
                }
                else
                {
                    Visit(child.Children, child);
                }
            }
        }
    }

    /// <summary>Looks up a page without resolving its view or view model.</summary>
    public GalleryCatalogEntry? Find(EntityKey key) => _byKey.GetValueOrDefault(key);

    /// <summary>Ranks exact, prefix, then substring matches. Ties retain navigation order.</summary>
    public IReadOnlyList<GalleryCatalogEntry> Search(string? query, bool isComponentsOnly = false)
    {
        var source = isComponentsOnly ? Components : Pages;
        if (string.IsNullOrWhiteSpace(query))
        {
            return source;
        }
        var term = query.Trim();
        return source.Select(page => (Page: page, Rank: page.Rank(term)))
                     .Where(match => match.Rank < 3)
                     .OrderBy(match => match.Rank)
                     .Select(match => match.Page).ToArray();
    }
}

/// <summary>Lightweight return location. Never retains a page, preview, or control.</summary>
public sealed record GalleryCatalogAnchor(EntityKey Source, EntityKey Entry, EntityKey? Category,
                                          string Query, bool IsFeatured, double Offset);
