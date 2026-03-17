using Haly.WebApp.Controllers;
using Haly.WebApp.Features.Todos;

namespace Haly.WebApp.Models.Todos;

/// <summary>
/// A track, an album, or a playlist that the user wants to listen to at some point in the future.
/// </summary>
public class Todo
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? ImageUrl { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public HalyUri Uri { get; set; }

    public string UserId { get; set; }
    public PrivateUser User { get; set; }
}
