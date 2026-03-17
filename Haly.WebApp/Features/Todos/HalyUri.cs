using System.Diagnostics.CodeAnalysis;

namespace Haly.WebApp.Features.Todos;

public readonly record struct HalyUri : IParsable<HalyUri>
{
    public string Scheme { get; init; }
    public string Resource { get; init; }
    public string Id { get; init; }

    public bool IsAlbum => Resource == "album";
    public bool IsPlaylist => Resource == "playlist";
    public bool IsTrack => Resource == "track";

    // public static explicit operator string(HalyUri uri) => uri.ToString();
    // todo: is this even used
    public static implicit operator string(HalyUri uri) => uri.ToString();

    public override string ToString() => $"{Scheme}:{Resource}:{Id}";

    // todo: add validation
    public static HalyUri Parse(string s, IFormatProvider? provider)
    {
        if (!TryParse(s, provider, out var result))
        {
            throw new ArgumentException("Invalid URI.", nameof(s));
        }

        return result;
    }

    public static bool TryParse([NotNullWhen(returnValue: true)] string? s, IFormatProvider? provider,
        out HalyUri result)
    {
        var segments =
            s?.Split(separator: ':', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];

        if (segments.Length != 3 || segments[0] != "spotify")
        {
            result = default;
            return false;
        }

        result = new HalyUri()
        {
            Scheme = segments[0],
            Resource = segments[1],
            Id = segments[2],
        };
        return true;
    }
}
