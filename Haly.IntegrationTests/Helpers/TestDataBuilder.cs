using Bogus;
using Haly.WebApp.Models;
using Haly.WebApp.Models.Cards;
using Haly.WebApp.ThirdPartyApis.Genius.Dtos;
using Mapster;

namespace Haly.IntegrationTests.Helpers;

public static class TestDataBuilder
{
    public static Faker<PrivateUser> Me => new Faker<PrivateUser>()
        .RuleFor(u => u.Id, f => f.Random.AlphaNumeric(length: 12))
        .RuleFor(u => u.Name, f => f.Internet.UserName())
        .RuleFor(u => u.Market, f => f.Address.CountryCode())
        .RuleFor(u => u.Plan, _ => Plan.Premium);

    public static Faker<PublicUser> PublicUser => new Faker<PublicUser>()
        .RuleFor(u => u.Id, f => f.Random.AlphaNumeric(length: 12))
        .RuleFor(u => u.Name, f => f.Internet.UserName())
        .RuleFor(u => u.FollowersTotal, f => f.Random.Int(min: 0, max: 1000));

    public static Faker<Playlist> Playlist => new Faker<Playlist>()
        .RuleFor(p => p.Id, f => f.Random.AlphaNumeric(length: 12))
        .RuleFor(p => p.Name, f => f.Commerce.ProductName())
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.SnapshotId, f => f.Random.AlphaNumeric(length: 12))
        .RuleFor(p => p.Owner, _ => Me.Generate().Adapt<Owner>())
        .RuleFor(p => p.LikesTotal, f => f.Random.Int(min: 0, max: 1000));

    public static Faker<Playlist> SpotifyPlaylist =>
        Playlist.RuleFor(p => p.Owner, _ => new Owner() { Id = "spotify", Name = "Spotify" });

    public static Faker<ArtistDetailed> Artist => new Faker<ArtistDetailed>()
        .RuleFor(a => a.Id, f => f.Random.Guid().ToString())
        .RuleFor(a => a.Name, f => f.Person.FullName)
        .RuleFor(a => a.Genres, f => [f.Music.Genre(), f.Music.Genre()])
        .RuleFor(a => a.FollowersTotal, f => f.Random.Int(min: 0, max: 1000));

    public static Faker<ReleaseItem> ReleaseItem => new Faker<ReleaseItem>()
        .RuleFor(i => i.Id, f => f.Random.AlphaNumeric(length: 12))
        .RuleFor(i => i.Name, f => f.Commerce.ProductName())
        .RuleFor(i => i.Type, _ => AlbumType.Album)
        .RuleFor(i => i.Artists, _ => [Artist.Generate().Adapt<ArtistBrief>()])
        .RuleFor(i => i.ReleaseDate, f => f.Date.PastDateOnly());

    public static Faker<Lyrics> Lyrics => new Faker<Lyrics>()
        .CustomInstantiator(f =>
        {
            var id = f.Random.AlphaNumeric(length: 12);
            var url = f.Internet.Url();

            return new Lyrics(id, url);
        });

    public static Faker<ResultItemDto> GeniusApiResultItem => new Faker<ResultItemDto>()
        .RuleFor(i => i.Title, f => f.Commerce.ProductName())
        .RuleFor(i => i.Url, f => f.Internet.Url())
        .RuleFor(i => i.PrimaryArtist, f => new PrimaryArtistDto { Name = f.Person.FullName });
}
