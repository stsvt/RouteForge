using Newtonsoft.Json;

namespace RouteForge.Core.Models;

public record Center(
    [property: JsonProperty("lat")] double Lat,
    [property: JsonProperty("lon")] double Lon);

public record Element
{
    [JsonProperty("type")] public string? Type { get; init; }
    [JsonProperty("id")] public long Id { get; init; }
    [JsonProperty("lat")] public double? Lat { get; init; }
    [JsonProperty("lon")] public double? Lon { get; init; }
    [JsonProperty("center")] public Center? Center { get; init; }
    [JsonProperty("tags")] public Dictionary<string, string>? Tags { get; init; }

    public (double Lat, double Lon)? Coordinates
    {
        get
        {
            if (Lat is double lat && Lon is double lon)
                return (lat, lon);

            if (Center is not null)
                return (Center.Lat, Center.Lon);

            return null;
        }
    }

    public bool IsPostOffice =>
        Tags is not null && Tags.TryGetValue("amenity", out var amenity) && amenity == "post_office";

    public bool HasOperator(params string[] names)
    {
        if (Tags is null) return false;

        string? brand = Tags.GetValueOrDefault("brand");
        string? op = Tags.GetValueOrDefault("operator");

        return names.Any(n =>
            string.Equals(brand, n, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(op, n, StringComparison.OrdinalIgnoreCase));
    }
}

public record DataItem
{
    [JsonProperty("elements")] public required List<Element> Elements { get; init; }
}