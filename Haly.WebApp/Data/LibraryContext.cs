using System.Globalization;
using Haly.WebApp.Controllers;
using Haly.WebApp.Features.Todos;
using Haly.WebApp.Models;
using Haly.WebApp.Models.Jobs;
using Haly.WebApp.Models.Todos;
using Haly.WebApp.Models.Tracks;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Data;

public class LibraryContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<PrivateUser> Users { get; set; }
    public DbSet<Playlist> Playlists { get; set; }
    public DbSet<PlaylistTrack> PlaylistTracks { get; set; }

    public DbSet<Todo> Todos { get; set; }

    // public DbSet<TodoPlaylist> TodoPlaylists { get; set; }
    public DbSet<Lyrics> LyricsSet { get; set; }
    public DbSet<RefetchPlaylistTracksJob> RefetchPlaylistTracksJobs { get; set; }
    public DbSet<CollectNewReleasesJob> CollectNewReleasesJobs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum<Plan>()
            .HasPostgresEnum<TrackType>();

        modelBuilder.Entity<PlaylistTrack>()
            .HasKey(t => new { t.PlaylistId, t.PositionInPlaylist });

        modelBuilder.Entity<Lyrics>(entity =>
        {
            entity.ToTable("Lyrics")
                .Property(l => l.Id)
                .ValueGeneratedNever();
        });

        modelBuilder.Entity<Todo>()
            .HasIndex(t => new { t.UserId, t.Uri });

        modelBuilder.Entity<Todo>()
            .Property(t => t.Uri)
            .HasConversion<string>(uri => uri, text => HalyUri.Parse(text, CultureInfo.InvariantCulture));
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.EnableSensitiveDataLogging();
    }
}
