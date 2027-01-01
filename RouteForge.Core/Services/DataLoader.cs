using Newtonsoft.Json;
using RouteForge.Core.Models;

namespace RouteForge.Core.Services;

public static class DataLoader
{
    public static List<Element> LoadElements(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("File doesn't exist");
            return [];
        }

        string jsonText = File.ReadAllText(filePath);
        var response = JsonConvert.DeserializeObject<DataItem>(jsonText);

        if (response?.Elements is null)
        {
            Console.WriteLine("Failed to parse JSON or elements list is empty.");
        }

        return response?.Elements ?? [];
    }
    
    public static List<PostOffice> ExtractLocations(IEnumerable<Element> elements, Random rng,
        params string[] operatorNames)
    {
        return elements
            .Where(x => x.Coordinates is not null
                        && x.IsPostOffice
                        && x.HasOperator(operatorNames))
            .Select((x, index) => new PostOffice(
                OsmId: x.Id,
                Name: x.Tags?.GetValueOrDefault("name") ?? $"Відділення #{x.Id}",
                Lat: x.Coordinates!.Value.Lat,
                Lon: x.Coordinates!.Value.Lon,
                Demand: index == 0 ? 0 : rng.Next(1, 25)))
            .ToList();
    }
}