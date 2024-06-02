using Haly.WebApp.Data;
using Haly.WebApp.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Features.CurrentUser.GetLikedSongs;

public record GetMyLikedSongsQuery(PrivateUser User) : IRequest<GetMyLikedSongsQueryResponse>;

public class GetMyLikedSongsQueryHandler(LibraryContext db)
    : IRequestHandler<GetMyLikedSongsQuery, GetMyLikedSongsQueryResponse>
{
    public async Task<GetMyLikedSongsQueryResponse> Handle(GetMyLikedSongsQuery request,
        CancellationToken cancellationToken)
    {
        var collectionId = request.User.LikedSongsCollectionId;

        var songs = await db.PlaylistTracks.Where(t => t.PlaylistId == collectionId).ToListAsync(cancellationToken);

        // 'Liked Songs' cannot have null ids.
        var likedSongIdByPlaybackId = songs.DistinctBy(t => t.PlaybackId)
            .ToDictionary(track => track.PlaybackId!, track => track.Id!);

        return new GetMyLikedSongsQueryResponse(collectionId, likedSongIdByPlaybackId);
    }
}
