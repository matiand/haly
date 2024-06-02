using System.Net.Http.Headers;
using Haly.GeneratedClients;
using Haly.WebApp.Models;
using Mapster;

namespace Haly.WebApp.Features.CurrentUser.TokenManagement;

public class CurrentUserStore(IHttpClientFactory httpClientFactory) : ICurrentUserStore
{
    public PrivateUser? User { get; private set; }
    public string? Token { get; private set; }

    public bool IsEmpty => User is null || string.IsNullOrEmpty(Token);

    public async Task Update(string token)
    {
        var innerClient = httpClientFactory.CreateClient();
        innerClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var spotifyClient = new GeneratedSpotifyClient(innerClient);
        var user = await spotifyClient.GetCurrentUsersProfileAsync();

        Token = token;
        User = user.Adapt<PrivateUser>();
    }
}
