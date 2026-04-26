namespace AsRomaUltras.Domain.Entities;

public sealed class SiteSection
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public ICollection<Page> Pages { get; set; } = [];
}

public sealed class Page
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroText { get; set; } = string.Empty;
    public string SeoTitle { get; set; } = string.Empty;
    public string SeoDescription { get; set; } = string.Empty;
    public bool ShowInNavigation { get; set; }
    public int SortOrder { get; set; }
    public int? ParentPageId { get; set; }
    public Page? ParentPage { get; set; }
    public ICollection<Page> ChildPages { get; set; } = [];
    public int? SiteSectionId { get; set; }
    public SiteSection? SiteSection { get; set; }
    public ICollection<PageBlock> Blocks { get; set; } = [];
}

public sealed class PageBlock
{
    public int Id { get; set; }
    public int PageId { get; set; }
    public Page Page { get; set; } = null!;
    public string BlockType { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Subheading { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string AccentText { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class NavigationMenu
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ICollection<NavigationItem> Items { get; set; } = [];
}

public sealed class NavigationItem
{
    public int Id { get; set; }
    public int NavigationMenuId { get; set; }
    public NavigationMenu NavigationMenu { get; set; } = null!;
    public int? ParentId { get; set; }
    public NavigationItem? Parent { get; set; }
    public ICollection<NavigationItem> Children { get; set; } = [];
    public string Label { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class Gallery
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public bool Featured { get; set; }
    public ICollection<GalleryItem> Items { get; set; } = [];
}

public sealed class GalleryItem
{
    public int Id { get; set; }
    public int GalleryId { get; set; }
    public Gallery Gallery { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class UpdateEntry
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateOnly PublishedOn { get; set; }
    public bool Featured { get; set; }
}

public sealed class MatchFeature
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Opponent { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateOnly MatchDate { get; set; }
    public string Scoreline { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public ICollection<MatchSection> Sections { get; set; } = [];
}

public sealed class MatchSection
{
    public int Id { get; set; }
    public int MatchFeatureId { get; set; }
    public MatchFeature MatchFeature { get; set; } = null!;
    public string SectionType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class LinkGroup
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public ICollection<ExternalLink> Links { get; set; } = [];
}

public sealed class ExternalLink
{
    public int Id { get; set; }
    public int LinkGroupId { get; set; }
    public LinkGroup LinkGroup { get; set; } = null!;
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class ContactInfo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string IntroText { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SecondaryEmail { get; set; } = string.Empty;
    public string ChatInfo { get; set; } = string.Empty;
}

public sealed class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsRead { get; set; }
}

public sealed class GuestbookEntry
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsApproved { get; set; }
}
