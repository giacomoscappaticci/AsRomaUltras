using AsRomaUltras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsRomaUltras.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SiteSection> SiteSections => Set<SiteSection>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<PageBlock> PageBlocks => Set<PageBlock>();
    public DbSet<NavigationMenu> NavigationMenus => Set<NavigationMenu>();
    public DbSet<NavigationItem> NavigationItems => Set<NavigationItem>();
    public DbSet<Gallery> Galleries => Set<Gallery>();
    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
    public DbSet<UpdateEntry> Updates => Set<UpdateEntry>();
    public DbSet<MatchFeature> Matches => Set<MatchFeature>();
    public DbSet<MatchSection> MatchSections => Set<MatchSection>();
    public DbSet<LinkGroup> LinkGroups => Set<LinkGroup>();
    public DbSet<ExternalLink> ExternalLinks => Set<ExternalLink>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<GuestbookEntry> GuestbookEntries => Set<GuestbookEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SiteSection>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Name).HasMaxLength(180);
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<Page>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Route).HasMaxLength(200);
            entity.Property(x => x.Title).HasMaxLength(220);
            entity.Property(x => x.Summary).HasMaxLength(500);
            entity.Property(x => x.HeroTitle).HasMaxLength(220);
            entity.Property(x => x.SeoTitle).HasMaxLength(220);
            entity.Property(x => x.SeoDescription).HasMaxLength(500);
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.Route).IsUnique();
            entity.HasOne(x => x.SiteSection)
                .WithMany(x => x.Pages)
                .HasForeignKey(x => x.SiteSectionId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.ParentPage)
                .WithMany(x => x.ChildPages)
                .HasForeignKey(x => x.ParentPageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PageBlock>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BlockType).HasMaxLength(80);
            entity.Property(x => x.Heading).HasMaxLength(220);
            entity.Property(x => x.Subheading).HasMaxLength(220);
            entity.Property(x => x.AccentText).HasMaxLength(220);
            entity.Property(x => x.ImageUrl).HasMaxLength(260);
            entity.HasOne(x => x.Page)
                .WithMany(x => x.Blocks)
                .HasForeignKey(x => x.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NavigationMenu>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Key).HasMaxLength(80);
            entity.Property(x => x.Name).HasMaxLength(120);
            entity.HasIndex(x => x.Key).IsUnique();
        });

        modelBuilder.Entity<NavigationItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Label).HasMaxLength(120);
            entity.Property(x => x.Route).HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(240);
            entity.HasOne(x => x.NavigationMenu)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.NavigationMenuId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Gallery>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.CoverImageUrl).HasMaxLength(260);
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<GalleryItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.ImageUrl).HasMaxLength(260);
            entity.HasOne(x => x.Gallery)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.GalleryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UpdateEntry>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Title).HasMaxLength(220);
            entity.Property(x => x.Summary).HasMaxLength(500);
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<MatchFeature>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Title).HasMaxLength(220);
            entity.Property(x => x.Opponent).HasMaxLength(120);
            entity.Property(x => x.Venue).HasMaxLength(200);
            entity.Property(x => x.Scoreline).HasMaxLength(40);
            entity.Property(x => x.CoverImageUrl).HasMaxLength(260);
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<MatchSection>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SectionType).HasMaxLength(80);
            entity.Property(x => x.Title).HasMaxLength(220);
            entity.HasOne(x => x.MatchFeature)
                .WithMany(x => x.Sections)
                .HasForeignKey(x => x.MatchFeatureId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LinkGroup>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Slug).HasMaxLength(120);
            entity.Property(x => x.Title).HasMaxLength(160);
            entity.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<ExternalLink>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Label).HasMaxLength(180);
            entity.Property(x => x.Url).HasMaxLength(500);
            entity.Property(x => x.Description).HasMaxLength(320);
            entity.HasOne(x => x.LinkGroup)
                .WithMany(x => x.Links)
                .HasForeignKey(x => x.LinkGroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContactInfo>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(180);
            entity.Property(x => x.Email).HasMaxLength(180);
            entity.Property(x => x.SecondaryEmail).HasMaxLength(180);
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(180);
            entity.Property(x => x.Email).HasMaxLength(180);
            entity.Property(x => x.Subject).HasMaxLength(220);
        });

        modelBuilder.Entity<GuestbookEntry>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DisplayName).HasMaxLength(120);
            entity.Property(x => x.Message).HasMaxLength(1000);
        });
    }
}
