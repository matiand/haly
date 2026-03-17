using System.ComponentModel.DataAnnotations.Schema;

namespace Haly.WebApp.Models.Todos;

/// <summary>
/// Represents a list of tracks made up from multiple <see cref="Todo"/>.
/// </summary>
public class TodoPlaylist
{
    public string Id { get; set; }
    public List<Todo> Todos { get; set; }

    // todo: probably different type
    // [Column(TypeName = "jsonb")]
    // public List<string> TrackIds { get; set; }

    public DateTimeOffset AddedAt { get; set; }
}
