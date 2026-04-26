using AsRomaUltras.Application.Contracts;

namespace AsRomaUltras.Application.Abstractions;

public interface ISiteContentService
{
    Task<SiteConfigDto> GetSiteConfigAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<SectionDto>> GetSectionsAsync(CancellationToken cancellationToken);
    Task<NavigationMenuDto?> GetNavigationMenuAsync(string key, CancellationToken cancellationToken);
    Task<PageDto?> GetPageBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<UpdateSummaryDto>> GetUpdatesAsync(CancellationToken cancellationToken);
    Task<UpdateDto?> GetUpdateBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<GallerySummaryDto>> GetGalleriesAsync(CancellationToken cancellationToken);
    Task<GalleryDto?> GetGalleryBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<MatchSummaryDto>> GetMatchesAsync(CancellationToken cancellationToken);
    Task<MatchDto?> GetMatchBySlugAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<LinkGroupDto>> GetLinkGroupsAsync(CancellationToken cancellationToken);
    Task<ContactInfoDto?> GetContactInfoAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GuestbookEntryDto>> GetGuestbookEntriesAsync(CancellationToken cancellationToken);
    Task<GuestbookEntryDto> AddGuestbookEntryAsync(CreateGuestbookEntryRequest request, CancellationToken cancellationToken);
    Task<SubmissionResultDto> AddContactMessageAsync(CreateContactMessageRequest request, CancellationToken cancellationToken);
}
