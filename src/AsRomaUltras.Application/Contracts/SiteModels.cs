namespace AsRomaUltras.Application.Contracts;

public sealed record SiteConfigDto(
    string SiteTitle,
    string SiteTagline,
    string BackgroundColor,
    string SurfaceColor,
    string AccentColor,
    string HeaderImageUrl);

public sealed record SectionDto(
    string Slug,
    string Name,
    string Description,
    int SortOrder);

public sealed record NavigationMenuDto(
    string Key,
    string Name,
    IReadOnlyList<NavigationItemDto> Items);

public sealed record NavigationItemDto(
    string Label,
    string Route,
    string Description,
    int SortOrder,
    IReadOnlyList<NavigationItemDto> Children);

public sealed record PageBlockDto(
    string BlockType,
    string Heading,
    string Subheading,
    string Body,
    string AccentText,
    string ImageUrl,
    int SortOrder);

public sealed record ChildPageDto(
    string Slug,
    string Route,
    string Title,
    string Summary,
    int SortOrder);

public sealed record PageDto(
    string Slug,
    string Route,
    string Title,
    string Summary,
    string HeroTitle,
    string HeroText,
    IReadOnlyList<PageBlockDto> Blocks,
    IReadOnlyList<ChildPageDto> ChildPages);

public sealed record GallerySummaryDto(
    string Slug,
    string Title,
    string Summary,
    string CoverImageUrl,
    bool Featured);

public sealed record GalleryItemDto(
    string Title,
    string Caption,
    string ImageUrl,
    int SortOrder);

public sealed record GalleryDto(
    string Slug,
    string Title,
    string Summary,
    string CoverImageUrl,
    IReadOnlyList<GalleryItemDto> Items);

public sealed record UpdateSummaryDto(
    string Slug,
    string Title,
    string Summary,
    DateOnly PublishedOn,
    bool Featured);

public sealed record UpdateDto(
    string Slug,
    string Title,
    string Summary,
    string Body,
    DateOnly PublishedOn);

public sealed record MatchSummaryDto(
    string Slug,
    string Title,
    string Summary,
    string Opponent,
    string Venue,
    DateOnly MatchDate,
    string Scoreline,
    string CoverImageUrl);

public sealed record MatchSectionDto(
    string SectionType,
    string Title,
    string Body,
    int SortOrder);

public sealed record MatchDto(
    string Slug,
    string Title,
    string Summary,
    string Opponent,
    string Venue,
    DateOnly MatchDate,
    string Scoreline,
    string CoverImageUrl,
    IReadOnlyList<MatchSectionDto> Sections);

public sealed record ExternalLinkDto(
    string Label,
    string Url,
    string Description,
    int SortOrder);

public sealed record LinkGroupDto(
    string Slug,
    string Title,
    string Summary,
    IReadOnlyList<ExternalLinkDto> Links);

public sealed record ContactInfoDto(
    string Title,
    string IntroText,
    string Email,
    string SecondaryEmail,
    string ChatInfo);

public sealed record GuestbookEntryDto(
    int Id,
    string DisplayName,
    string Message,
    DateTime CreatedAtUtc);

public sealed record CreateGuestbookEntryRequest(
    string DisplayName,
    string Message);

public sealed record CreateContactMessageRequest(
    string Name,
    string Email,
    string Subject,
    string Message);

public sealed record SubmissionResultDto(
    string Message,
    DateTime CreatedAtUtc);
