using Newtonsoft.Json;
using RouteForge.Core.Models;

namespace RouteForge.Core.Services;

public static class GeoJsonExporter
{
    public static void SaveRoutes(List<List<int>> routes, ProblemInstance problem, string filePath)
    {
        var features = new List<object>();

        // 1. Палітра кольорів для маршрутів різних машин
        string[] colors = ["#e6194b", "#3cb44b", "#4363d8", "#f58231", "#911eb4", "#46f0f0", "#f032e6"];

        // 2. Додаємо точку ДЕПО (індекс 0)
        var depot = problem.Offices[0];
        features.Add(new
        {
            type = "Feature",
            properties = new
            {
                name = $"ДЕПО: {depot.Name}",
                marker_color = "#000000", // чорний маркер (у geojson.io працює через дефіс, див. нижче)
                marker_size = "large"
            },
            geometry = new
            {
                type = "Point",
                coordinates = new[] { depot.Lon, depot.Lat }
            }
        });

        // 3. Додаємо кожен маршрут як LineString + точки відділень
        for (int r = 0; r < routes.Count; r++)
        {
            var route = routes[r];
            string color = colors[r % colors.Length];

            // Координати лінії: депо -> точка 1 -> ... -> остання точка -> депо
            var lineCoords = new List<double[]> { new[] { depot.Lon, depot.Lat } };

            foreach (var officeId in route)
            {
                var office = problem.Offices[officeId];
                lineCoords.Add(new[] { office.Lon, office.Lat });

                // Точка самого відділення
                features.Add(new
                {
                    type = "Feature",
                    properties = new
                    {
                        name = office.Name,
                        demand = office.Demand,
                        route = r + 1
                    },
                    geometry = new
                    {
                        type = "Point",
                        coordinates = new[] { office.Lon, office.Lat }
                    }
                });
            }

            // Повернення в депо
            lineCoords.Add(new[] { depot.Lon, depot.Lat });

            // Лінія маршруту
            features.Add(new
            {
                type = "Feature",
                properties = new Dictionary<string, object>
                {
                    ["name"] = $"Маршрут #{r + 1}",
                    ["stroke"] = color,
                    ["stroke-width"] = 3,
                    ["stroke-opacity"] = 0.9
                },
                geometry = new
                {
                    type = "LineString",
                    coordinates = lineCoords
                }
            });
        }

        var geoJson = new
        {
            type = "FeatureCollection",
            features
        };

        string json = JsonConvert.SerializeObject(geoJson, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }
}
