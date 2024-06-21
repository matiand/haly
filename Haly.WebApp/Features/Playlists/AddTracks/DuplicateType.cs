using System.Text.Json.Serialization;

namespace Haly.WebApp.Features.Playlists.AddTracks;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DuplicateType
{
    None,
    Some,
    All,
}
