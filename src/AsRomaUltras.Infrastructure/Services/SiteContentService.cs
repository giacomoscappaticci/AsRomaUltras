using AsRomaUltras.Application.Abstractions;
using AsRomaUltras.Application.Contracts;
using AsRomaUltras.Domain.Entities;
using AsRomaUltras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AsRomaUltras.Infrastructure.Services;

public sealed class SiteContentService(AppDbContext dbContext) : ISiteContentService
{
    public Task<SiteConfigDto> GetSiteConfigAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new SiteConfigDto(
            "AS Roma Ultras Archive",
            "Struttura fedele all'originale, esperienza frontend modernizzata.",
            "#4E0F18",
            "#681722",
            "#C7A24A",
            "/assets/placeholders/hero-stadium.svg"));

    public async Task<IReadOnlyList<SectionDto>> GetSectionsAsync(CancellationToken cancellationToken) =>
        await dbContext.SiteSections
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .Select(x => new SectionDto(x.Slug, x.Name, x.Description, x.SortOrder))
            .ToListAsync(cancellationToken);

    public async Task<NavigationMenuDto?> GetNavigationMenuAsync(string key, CancellationToken cancellationToken)
    {
        var menu = await dbContext.NavigationMenus
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Children)
            .SingleOrDefaultAsync(x => x.Key == key, cancellationToken);

        return menu is null
            ? null
            : new NavigationMenuDto(menu.Key, menu.Name, MapNavigationItems(menu.Items.Where(x => x.ParentId is null)));
    }

    public async Task<PageDto?> GetPageBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var page = await dbContext.Pages
            .AsNoTracking()
            .Include(x => x.Blocks)
            .Include(x => x.ChildPages)
            .SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        return page is null
            ? null
            : new PageDto(
                page.Slug,
                page.Route,
                page.Title,
                page.Summary,
                page.HeroTitle,
                page.HeroText,
                page.Blocks
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new PageBlockDto(
                        x.BlockType,
                        x.Heading,
                        x.Subheading,
                        x.Body,
                        x.AccentText,
                        x.ImageUrl,
                        x.SortOrder))
                    .ToList(),
                page.ChildPages
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new ChildPageDto(
                        x.Slug,
                        x.Route,
                        x.Title,
                        x.Summary,
                        x.SortOrder))
                    .ToList());
    }

    public async Task<IReadOnlyList<UpdateSummaryDto>> GetUpdatesAsync(CancellationToken cancellationToken) =>
        await dbContext.Updates
            .AsNoTracking()
            .OrderByDescending(x => x.PublishedOn)
            .Select(x => new UpdateSummaryDto(x.Slug, x.Title, x.Summary, x.PublishedOn, x.Featured))
            .ToListAsync(cancellationToken);

    public async Task<UpdateDto?> GetUpdateBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var update = await dbContext.Updates
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        return update is null
            ? null
            : new UpdateDto(update.Slug, update.Title, update.Summary, update.Body, update.PublishedOn);
    }

    public async Task<IReadOnlyList<GallerySummaryDto>> GetGalleriesAsync(CancellationToken cancellationToken) =>
        await dbContext.Galleries
            .AsNoTracking()
            .OrderByDescending(x => x.Featured)
            .ThenBy(x => x.Title)
            .Select(x => new GallerySummaryDto(x.Slug, x.Title, x.Summary, x.CoverImageUrl, x.Featured))
            .ToListAsync(cancellationToken);

    public async Task<GalleryDto?> GetGalleryBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var gallery = await dbContext.Galleries
            .AsNoTracking()
            .Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        return gallery is null
            ? null
            : new GalleryDto(
                gallery.Slug,
                gallery.Title,
                gallery.Summary,
                gallery.CoverImageUrl,
                gallery.Items
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new GalleryItemDto(x.Title, x.Caption, x.ImageUrl, x.SortOrder))
                    .ToList());
    }

    public async Task<IReadOnlyList<MatchSummaryDto>> GetMatchesAsync(CancellationToken cancellationToken) =>
        await dbContext.Matches
            .AsNoTracking()
            .OrderByDescending(x => x.MatchDate)
            .Select(x => new MatchSummaryDto(
                x.Slug,
                x.Title,
                x.Summary,
                x.Opponent,
                x.Venue,
                x.MatchDate,
                x.Scoreline,
                x.CoverImageUrl))
            .ToListAsync(cancellationToken);

    public async Task<MatchDto?> GetMatchBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var match = await dbContext.Matches
            .AsNoTracking()
            .Include(x => x.Sections)
            .SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        return match is null
            ? null
            : new MatchDto(
                match.Slug,
                match.Title,
                match.Summary,
                match.Opponent,
                match.Venue,
                match.MatchDate,
                match.Scoreline,
                match.CoverImageUrl,
                match.Sections
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new MatchSectionDto(x.SectionType, x.Title, x.Body, x.SortOrder))
                    .ToList());
    }

    public async Task<IReadOnlyList<LinkGroupDto>> GetLinkGroupsAsync(CancellationToken cancellationToken) =>
        await dbContext.LinkGroups
            .AsNoTracking()
            .Include(x => x.Links)
            .OrderBy(x => x.Title)
            .Select(x => new LinkGroupDto(
                x.Slug,
                x.Title,
                x.Summary,
                x.Links
                    .OrderBy(link => link.SortOrder)
                    .Select(link => new ExternalLinkDto(link.Label, link.Url, link.Description, link.SortOrder))
                    .ToList()))
            .ToListAsync(cancellationToken);

    public async Task<ContactInfoDto?> GetContactInfoAsync(CancellationToken cancellationToken)
    {
        var info = await dbContext.ContactInfos
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return info is null
            ? null
            : new ContactInfoDto(info.Title, info.IntroText, info.Email, info.SecondaryEmail, info.ChatInfo);
    }

    public async Task<IReadOnlyList<GuestbookEntryDto>> GetGuestbookEntriesAsync(CancellationToken cancellationToken) =>
        await dbContext.GuestbookEntries
            .AsNoTracking()
            .Where(x => x.IsApproved)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new GuestbookEntryDto(x.Id, x.DisplayName, x.Message, x.CreatedAtUtc))
            .ToListAsync(cancellationToken);

    public async Task<GuestbookEntryDto> AddGuestbookEntryAsync(CreateGuestbookEntryRequest request, CancellationToken cancellationToken)
    {
        var entry = new GuestbookEntry
        {
            DisplayName = request.DisplayName.Trim(),
            Message = request.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsApproved = true
        };

        dbContext.GuestbookEntries.Add(entry);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new GuestbookEntryDto(entry.Id, entry.DisplayName, entry.Message, entry.CreatedAtUtc);
    }

    public async Task<SubmissionResultDto> AddContactMessageAsync(CreateContactMessageRequest request, CancellationToken cancellationToken)
    {
        var message = new ContactMessage
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsRead = false
        };

        dbContext.ContactMessages.Add(message);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new SubmissionResultDto("Messaggio ricevuto nel backend mock.", message.CreatedAtUtc);
    }

    private static IReadOnlyList<NavigationItemDto> MapNavigationItems(IEnumerable<NavigationItem> items) =>
        items.OrderBy(x => x.SortOrder)
            .Select(x => new NavigationItemDto(
                x.Label,
                x.Route,
                x.Description,
                x.SortOrder,
                MapNavigationItems(x.Children)))
            .ToList();
}
