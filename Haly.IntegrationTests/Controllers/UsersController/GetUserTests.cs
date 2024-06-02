using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Users.GetUser;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.UsersController;

public class GetUserTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns200Ok_WhenUserIsFound()
    {
        // Arrange
        var user = TestDataBuilder.PublicUser.Generate();

        var httpClient = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .MockSpotifyService(spotify =>
            {
                spotify.GetUser(Arg.Any<string>()).Returns(user);
                spotify
                .IsCurrentUserFollowingCreator(WebApp.Models.CreatorType.User, Arg.Any<string>())
                .Returns(returnThis: true);
            })
            .CreateClient();

        // Act
        var response = await httpClient.GetAsync($"/Users/{user.Id}");
        var foundUser = await response.Content.ReadFromJsonAsync<UserProfileDto>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        foundUser.Should().BeEquivalentTo(user);
        foundUser!.IsFollowed.Should().BeTrue();
    }
}
